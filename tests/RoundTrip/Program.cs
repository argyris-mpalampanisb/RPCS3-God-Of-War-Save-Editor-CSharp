// Round-trip / regression test for the GoW save editor.
//
//   dotnet run --project tests/RoundTrip -- <RPCS3 savedata folder> [--keep]
//
// The savedata folder (…/dev_hdd0/home/00000001/savedata) is only READ. Every save folder
// the test recognises is copied into a temporary work folder, and all edits happen there.
// At the end the test checks that the source files are unchanged. Games whose saves aren't
// found are skipped. The main rule: opening and saving without edits must give
// byte-identical files.
using System.Security.Cryptography;
using GodOfWarCSharpSE.Converters;
using GodOfWarCSharpSE.Models;
using GodOfWarCSharpSE.ViewModels;

string? source = args.FirstOrDefault(a => !a.StartsWith("--")) ?? Environment.GetEnvironmentVariable("GOWSE_SAVEDATA");
bool keep = args.Contains("--keep");
if (source is null || !Directory.Exists(source))
{
    Console.Error.WriteLine("usage: RoundTrip <RPCS3 savedata folder> [--keep]   (or set GOWSE_SAVEDATA)");
    return 2;
}

// Must be set before SaveIO is first used, so backups go to the work folder
string work = Path.Combine(Path.GetTempPath(), "gowse-roundtrip-" + Guid.NewGuid().ToString("N")[..8]);
Environment.SetEnvironmentVariable("GOWSE_BACKUP_DIR", Path.Combine(work, "backups"));
string orig = Path.Combine(work, "orig"), saves = Path.Combine(work, "saves");

// --- find save folders by game ---
var dirs = Directory.GetDirectories(source).Select(Path.GetFileName).OfType<string>().Order().ToList();
bool Has(string d, string file) => File.Exists(Path.Combine(source, d, file));
string? gow1 = dirs.FirstOrDefault(d => d.Contains("GOW1", StringComparison.OrdinalIgnoreCase) && Has(d, "MASTER.BIN"));
string? gow2 = dirs.FirstOrDefault(d => d.Contains("GOW2", StringComparison.OrdinalIgnoreCase) && Has(d, "MASTER.BIN"));
string[] gow3Ids = ["BCES00510", "BCUS98111"], gowaIds = ["BCES01741", "BCUS98232"];
var gow3 = dirs.Where(d => gow3Ids.Any(d.StartsWith) && Has(d, "SAVEDATA")).ToList();
string? gowa = dirs.FirstOrDefault(d => gowaIds.Any(d.StartsWith) && Has(d, "DAT-1"));

var used = new[] { gow1, gow2, gowa }.OfType<string>().Concat(gow3).ToList();
if (used.Count == 0) { Console.Error.WriteLine($"No GoW save folders found in {source}"); return 2; }

Dictionary<string, string> Hashes() => used
    .SelectMany(d => Directory.GetFiles(Path.Combine(source, d)))
    .ToDictionary(f => f, f => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(f))));
var sourceBefore = Hashes();

foreach (var d in used)
    foreach (var dest in new[] { orig, saves })
    {
        Directory.CreateDirectory(Path.Combine(dest, d));
        foreach (var f in Directory.GetFiles(Path.Combine(source, d)))
            File.Copy(f, Path.Combine(dest, d, Path.GetFileName(f)));
    }
Console.WriteLine($"Testing on copies in {work}\n");

int fails = 0, skips = 0;
void Check(bool ok, string msg) { Console.WriteLine((ok ? "PASS " : "FAIL ") + msg); if (!ok) fails++; }
void Skip(string msg) { Console.WriteLine("SKIP " + msg); skips++; }
void Info(string msg) => Console.WriteLine("     " + msg);
byte[] Saved(string rel) => File.ReadAllBytes(Path.Combine(saves, rel));
string Diff(string rel)
{
    var a = File.ReadAllBytes(Path.Combine(orig, rel)); var b = Saved(rel);
    if (a.Length != b.Length) return $"size {a.Length} -> {b.Length}";
    var d = Enumerable.Range(0, a.Length).Where(i => a[i] != b[i]).ToList();
    return d.Count == 0 ? "identical" : $"{d.Count} bytes differ: " + string.Join(", ", d.Take(12).Select(i => $"0x{i:X}:{a[i]:X2}->{b[i]:X2}"));
}
void Identical(string rel, string label) { string d = Diff(rel); Check(d == "identical", $"{label}: {d}"); }
uint Stored(byte[] d) => (uint)(d[^4] << 24 | d[^3] << 16 | d[^2] << 8 | d[^1]);
bool ChecksumOk(byte[] d) => SaveFile.ComputeChecksum(d.AsSpan(0, d.Length - 4)) == Stored(d);
int FirstSlot(string dir) => Enumerable.Range(0, 10).FirstOrDefault(i => File.Exists(Path.Combine(saves, dir, $"DATA0{i}.BIN")), -1);

// New Game: first click only asks; second click writes the bundled template with a valid
// checksum and resets the slot's MASTER.BIN record (play time 0), leaving other records alone.
void NewGameChecks(string game, string dir, int slot, Action select, Action restart, Func<string> status)
{
    string data = $"{dir}/DATA0{slot}.BIN", master = $"{dir}/MASTER.BIN";
    select();
    var before = Saved(data); var mBefore = Saved(master);
    restart();
    Check(before.SequenceEqual(Saved(data)) && status().Contains("again"), $"{game} New Game asks before resetting ({status()})");
    restart();
    var after = Saved(data); var m = Saved(master);
    int rec = 16 * slot;
    Check(after.Length == before.Length && ChecksumOk(after) && !after.SequenceEqual(before),
          $"{game} New Game writes a full-size template with a valid checksum ({after.Length} bytes)");
    Check(m.AsSpan(rec + 8, 4).ToArray().All(b => b == 0) && m[rec + 0xD] == 1,
          $"{game} New Game resets play time / progress in MASTER.BIN record {slot}");
    bool othersSame = Enumerable.Range(0, m.Length).All(i => (i >= rec && i < rec + 16) || m[i] == mBefore[i]);
    Check(othersSame, $"{game} New Game leaves the rest of MASTER.BIN alone");
    var bak = Directory.GetFiles(SaveIO.LastBackupFolder, Path.GetFileName(data));
    Check(bak.Length == 1 && File.ReadAllBytes(bak[0]).SequenceEqual(before), $"{game} New Game backed up the old slot first");
}

// --- checksum algorithm vs. files written by the game ---
foreach (var d in new[] { gow1, gow2 }.OfType<string>())
    foreach (var f in Directory.GetFiles(Path.Combine(orig, d), "DATA0*.BIN").Order())
        Check(ChecksumOk(File.ReadAllBytes(f)), $"checksum matches game: {d}/{Path.GetFileName(f)}");

// --- GoW1 ---
if (gow1 is null || FirstSlot(gow1) < 0) Skip("GoW1: no MASTER.BIN + DATA0x.BIN folder (name containing GOW1)");
else
{
    int slot = FirstSlot(gow1); string data = $"{gow1}/DATA0{slot}.BIN";
    var g1 = new GoW1ViewModel { Folder = Path.Combine(saves, gow1) };
    g1.OpenCommand.Execute(null);
    g1.SelectSlotCommand.Execute(slot.ToString());
    Info($"GoW1 slot {slot + 1}: health {g1.Health}, pos {g1.XPos},{g1.YPos},{g1.ZPos}");
    g1.SaveCommand.Execute(null);
    Identical(data, "GoW1 slot open+save is byte-identical");
    Identical($"{gow1}/MASTER.BIN", "GoW1 MASTER.BIN unchanged");

    g1.BocLevel = "6"; Check(g1.AthenasBlades, "GoW1 BoC level 6 ticks Athena's Blades");
    g1.BocLevel = "3"; Check(g1.BocLevel == "3" && !g1.AthenasBlades, $"GoW1 BoC 6 -> 3 keeps 3 (got {g1.BocLevel})");
    g1.AthenasBlades = true; g1.AthenasBlades = false; Check(g1.BocLevel == "1", "GoW1 unticking Athena's Blades at 6 -> 1");

    g1.SelectSlotCommand.Execute(slot.ToString());
    g1.Health = "123.5"; g1.SaveCommand.Execute(null);
    Check(ChecksumOk(Saved(data)), $"GoW1 edited slot has a valid checksum ({Diff(data)})");

    NewGameChecks("GoW1", gow1, slot, () => g1.SelectSlotCommand.Execute(slot.ToString()),
                  () => g1.RestartCommand.Execute(null), () => g1.StatusText);
}

// --- GoW2 ---
if (gow2 is null || FirstSlot(gow2) < 0) Skip("GoW2: no MASTER.BIN + DATA0x.BIN folder (name containing GOW2)");
else
{
    int slot = FirstSlot(gow2); string data = $"{gow2}/DATA0{slot}.BIN";
    var g2 = new GoW2ViewModel { Folder = Path.Combine(saves, gow2) };
    g2.OpenCommand.Execute(null);
    g2.SelectSlotCommand.Execute(slot.ToString());
    Info($"GoW2 slot {slot + 1}: magic {g2.SelectedMagic}, weapon {g2.SelectedSubWeapon}, costume {g2.Costume}");
    g2.SaveCommand.Execute(null);
    Identical(data, "GoW2 slot open+save is byte-identical");
    Identical($"{gow2}/MASTER.BIN", "GoW2 MASTER.BIN unchanged");

    var o = File.ReadAllBytes(Path.Combine(orig, data));
    Check(g2.SelectedMagic == o[217] && g2.SelectedSubWeapon == o[218], $"GoW2 shows both selections (magic {o[217]}, weapon {o[218]})");
    g2.SelectedMagic = 6; g2.SelectedSubWeapon = 14; g2.SaveCommand.Execute(null);
    var s = Saved(data);
    Check(s[217] == 6 && s[218] == 14 && ChecksumOk(s), $"GoW2 Atlas Quake + Spear of Destiny -> 217=6, 218=14 ({Diff(data)})");

    NewGameChecks("GoW2", gow2, slot, () => g2.SelectSlotCommand.Execute(slot.ToString()),
                  () => g2.RestartCommand.Execute(null), () => g2.StatusText);

    if (File.Exists(Path.Combine(saves, gow2, "DATA09.BIN")))
    {
        var mBefore = Saved($"{gow2}/MASTER.BIN");
        g2.SelectSlotCommand.Execute("9"); g2.SaveCommand.Execute(null);
        var m = Saved($"{gow2}/MASTER.BIN");
        Check(m[0xA2] == mBefore[0xA2] && m[0xA3] == mBefore[0xA3], "GoW2 slot 10 save leaves global flags 0xA2/0xA3 alone");
        Check(m.AsSpan(0, 0x90).SequenceEqual(mBefore.AsSpan(0, 0x90)), "GoW2 slot 10 save leaves other slot records alone");
    }
    else Skip("GoW2 slot 10 check: no DATA09.BIN");
}

// --- GoW3 ---
var g3 = new GoW3ViewModel();
g3.SaveCommand.Execute(null);
Check(g3.StatusText == "Open a save first.", "GoW3 Save before Open doesn't crash");
if (gow3.Count == 0) Skip($"GoW3: no {string.Join("/", gow3Ids)}-* folder with SAVEDATA");
foreach (var dir in gow3)
{
    g3.Folder = Path.Combine(saves, dir); g3.OpenCommand.Execute(null);
    if (!g3.StatusText.StartsWith("Loaded")) { Skip($"GoW3 {dir}: {g3.StatusText}"); continue; }
    g3.SaveCommand.Execute(null);
    Identical($"{dir}/SAVEDATA", $"GoW3 {dir} SAVEDATA open+save is byte-identical");
    if (File.Exists(Path.Combine(saves, dir, "PARAM.SFO")))
        Identical($"{dir}/PARAM.SFO", $"GoW3 {dir} PARAM.SFO unchanged");
}

// --- Ascension ---
if (gowa is null) Skip($"Ascension: no {string.Join("/", gowaIds)}-* folder with DAT-1");
else
{
    var ga = new GoWAViewModel { Folder = Path.Combine(saves, gowa) };
    ga.OpenCommand.Execute(null);
    if (!ga.IsLoaded) Skip("Ascension: no valid DAT-n slot: " + ga.StatusText.Replace("\n", " "));
    else
    {
        string data = $"{gowa}/DAT-{ga.SelectedChannel}";
        Info($"Ascension slot {ga.SelectedChannel}: health {ga.Health}, pos {ga.XPos},{ga.YPos},{ga.ZPos}");
        ga.SaveCommand.Execute(null);
        Identical(data, $"Ascension DAT-{ga.SelectedChannel} open+save is byte-identical");
        var snap = Saved(data);
        foreach (var it in ga.InventoryItems.Take(40)) it.IsChecked = true;
        ga.SaveCommand.Execute(null);
        Check(snap.SequenceEqual(Saved(data)), "Ascension more than 32 items refused, file untouched");
    }
}

// --- Radio converter ---
var conv = new IntToRadioConverter();
var ci = System.Globalization.CultureInfo.InvariantCulture;
Check(conv.Convert(10, typeof(bool?), "10", ci) is true && conv.Convert(0, typeof(bool?), "10", ci) is false, "radio converter uses ConverterParameter");
Check(conv.ConvertBack(true, typeof(int), "13", ci) is 13, "checking a radio writes its own value");
Check(conv.ConvertBack(false, typeof(int), "13", ci) == Avalonia.AvaloniaProperty.UnsetValue, "unchecking a radio writes nothing");
Check(new IntToRadioConverter { TargetValue = 2 }.Convert(2, typeof(bool?), null, ci) is true, "TargetValue works without a parameter (Ascension)");

// --- Backups and leftovers ---
Check(SaveIO.BackupRoot.StartsWith(work), "backups go to the test work folder");
var firstBackups = Directory.Exists(SaveIO.BackupRoot)
    ? Directory.GetFiles(SaveIO.BackupRoot, "*", SearchOption.AllDirectories) : [];
Check(firstBackups.Length > 0, $"backups were written ({firstBackups.Length} files)");
foreach (var b in firstBackups.GroupBy(f => Path.Combine(Path.GetFileName(Path.GetDirectoryName(Path.GetDirectoryName(f)!)!), Path.GetFileName(f)))
                              .Select(g => (rel: g.Key, first: g.Order().First())))
    if (File.Exists(Path.Combine(orig, b.rel)) && !File.ReadAllBytes(b.first).SequenceEqual(File.ReadAllBytes(Path.Combine(orig, b.rel))))
        Check(false, $"first backup of {b.rel} equals the original");
Check(!Directory.GetFiles(saves, "*", SearchOption.AllDirectories).Any(f => f.Contains(".tmp-gowse") || f.Contains(".bak")),
      "no temp or backup files left inside save folders");

// --- Source saves untouched ---
var sourceAfter = Hashes();
Check(sourceBefore.Count == sourceAfter.Count && sourceBefore.All(kv => sourceAfter.TryGetValue(kv.Key, out var h) && h == kv.Value),
      "source save folders were not modified");

if (keep) Console.WriteLine($"\nKept work folder: {work}");
else Directory.Delete(work, recursive: true);

Console.WriteLine(fails == 0 ? $"\nALL PASSED ({skips} skipped)" : $"\n{fails} FAILED ({skips} skipped)");
return fails == 0 ? 0 : 1;
