using GodOfWarCSharpSE.Models;
using System;
using System.IO;
namespace GodOfWarCSharpSE.Models;

public class GoW1Save
{
    // --- State ---
    private byte[] _data = [];
    private byte[] _master = [];
    public string SaveFolder { get; set; } = "";
    public string Filename { get; set; } = "";
    public int SlotNum { get; set; } = -1;  // -1 = master, 0-3 = slots
    public bool Modified { get; set; }
    public bool IsMaster => SlotNum == -1;

    // --- Master flags (offset 0x43) ---
    public bool BeatGame    { get => (_master[0x43] & 2) == 2;    set { _master[0x43] = (byte)((_master[0x43] & ~2) | (value ? 2 : 0)); Modified = true; } }
    public bool BeatVH      { get => (_master[0x43] & 4) == 4;    set { _master[0x43] = (byte)((_master[0x43] & ~4) | (value ? 4 : 0)); Modified = true; } }
    public bool BeatCotG    { get => (_master[0x43] & 8) == 8;    set { _master[0x43] = (byte)((_master[0x43] & ~8) | (value ? 8 : 0)); Modified = true; } }
    public bool Statues     { get => (_master[0x43] & 16) == 16;  set { _master[0x43] = (byte)((_master[0x43] & ~16) | (value ? 16 : 0)); Modified = true; } }

    // --- Slot data fields ---
    public string Wad1 { get => SaveFile.ReadAscii(_data, 8, 8); set { SaveFile.WriteAscii(_data, 8, value, 8); Modified = true; } }
    public bool Wad1Active { get => _data[0x12] != 0; set { _data[0x12] = (byte)(value ? 1 : 0); Modified = true; } }
    public string Wad2 { get => SaveFile.ReadAscii(_data, 19, 8); set { SaveFile.WriteAscii(_data, 19, value, 8); Modified = true; } }
    public bool Wad2Active { get => _data[0x1D] != 0; set { _data[0x1D] = (byte)(value ? 1 : 0); Modified = true; } }

    public float XPos { get => SaveFile.ReadSingle(_data, 0x4E, true); set { SaveFile.WriteSingle(_data, 0x4E, value, true); Modified = true; } }
    public float YPos { get => SaveFile.ReadSingle(_data, 0x52, true); set { SaveFile.WriteSingle(_data, 0x52, value, true); Modified = true; } }
    public float ZPos { get => SaveFile.ReadSingle(_data, 0x56, true); set { SaveFile.WriteSingle(_data, 0x56, value, true); Modified = true; } }

    // Only rewritten when toggled: the game uses several "swimming" values (1-3)
    public bool Swimming { get => _data[0x60] > 0 && _data[0x60] < 4; set { if (value == Swimming) return; _data[0x60] = (byte)(value ? 2 : 0); Modified = true; } }
    public float SecondsPlayed { get => SaveFile.ReadSingle(_data, 0x6A, true); set { SaveFile.WriteSingle(_data, 0x6A, value, true); Modified = true; } }

    public float Health { get => SaveFile.ReadSingle(_data, 0x76, true); set { SaveFile.WriteSingle(_data, 0x76, value, true); Modified = true; } }
    public float Magic { get => SaveFile.ReadSingle(_data, 0x7A, true); set { SaveFile.WriteSingle(_data, 0x7A, value, true); Modified = true; } }
    public float Rage { get => SaveFile.ReadSingle(_data, 0x7E, true); set { SaveFile.WriteSingle(_data, 0x7E, value, true); Modified = true; } }
    public float MagicRegen { get => SaveFile.ReadSingle(_data, 0x82, true); set { SaveFile.WriteSingle(_data, 0x82, value, true); Modified = true; } }
    public ushort RedOrbs { get => SaveFile.ReadUInt16(_data, 0x86, true); set { SaveFile.WriteUInt16(_data, 0x86, value, true); Modified = true; } }

    public byte HealthExt { get => _data[0x94]; set { _data[0x94] = value; Modified = true; } }
    public byte MagicExt { get => _data[0x95]; set { _data[0x95] = value; Modified = true; } }

    public byte PRLevel { get => (byte)(_data[0x96] + 1); set { _data[0x96] = (byte)(value - 1); Modified = true; } }
    public byte MGLevel { get => (byte)(_data[0x97] + 1); set { _data[0x97] = (byte)(value - 1); Modified = true; } }
    public byte ZFLevel { get => (byte)(_data[0x98] + 1); set { _data[0x98] = (byte)(value - 1); Modified = true; } }
    public byte AoHLevel { get => (byte)(_data[153] + 1); set { _data[153] = (byte)(value - 1); Modified = true; } }
    public byte BoALevel { get => (byte)(_data[154] + 1); set { _data[154] = (byte)(value - 1); Modified = true; } }
    public byte BoCLevel { get => (byte)(_data[0x9B] + 1); set { _data[0x9B] = (byte)(value - 1); Modified = true; } }

    public byte SelectedWeapon { get => _data[0x9C]; set { _data[0x9C] = value; Modified = true; } }
    public bool PRSelected { get => SelectedWeapon == 3; set { if (value) SelectedWeapon = 3; } }
    public bool MGSelected { get => SelectedWeapon == 4; set { if (value) SelectedWeapon = 4; } }
    public bool AoHSelected { get => SelectedWeapon == 5; set { if (value) SelectedWeapon = 5; } }
    public bool ZFSelected { get => SelectedWeapon == 6; set { if (value) SelectedWeapon = 6; } }

    public byte GorgonEyes { get => _data[0x9D]; set { _data[0x9D] = value; Modified = true; } }
    public byte PhoenixFeathers { get => _data[0x9E]; set { _data[0x9E] = value; Modified = true; } }
    public byte MuseKeys { get => _data[0x9F]; set { _data[0x9F] = value; Modified = true; } }

    public bool PoseidonsTrident { get => (_data[0xA0] & 1) == 1; set { _data[0xA0] = (byte)((_data[0xA0] & ~1) | (value ? 1 : 0)); Modified = true; } }

    public bool PRUnlocked { get => (_data[0xA1] & 0x04) != 0; set { _data[0xA1] = (byte)((_data[0xA1] & ~0x04) | (value ? 0x04 : 0)); Modified = true; } }
    public bool MGUnlocked { get => (_data[0xA1] & 0x08) != 0; set { _data[0xA1] = (byte)((_data[0xA1] & ~0x08) | (value ? 0x08 : 0)); Modified = true; } }
    public bool ZFUnlocked { get => (_data[0xA1] & 0x10) != 0; set { _data[0xA1] = (byte)((_data[0xA1] & ~0x10) | (value ? 0x10 : 0)); Modified = true; } }
    public bool AoHUnlocked { get => (_data[0xA1] & 0x20) != 0; set { _data[0xA1] = (byte)((_data[0xA1] & ~0x20) | (value ? 0x20 : 0)); Modified = true; } }
    public bool BoAUnlocked { get => (_data[0xA1] & 0x40) != 0; set { _data[0xA1] = (byte)((_data[0xA1] & ~0x40) | (value ? 0x40 : 0)); Modified = true; } }

    public string Camera { get => SaveFile.ReadAscii(_data, 0xAE, 24); set { SaveFile.WriteAscii(_data, 0xAE, value, 24); Modified = true; } }
    public string CamWad { get => SaveFile.ReadAscii(_data, 0xC6, 24); set { SaveFile.WriteAscii(_data, 0xC6, value, 24); Modified = true; } }

    public short MoviesSeen { get => SaveFile.ReadInt16(_data, 0x28A, true); set { SaveFile.WriteInt16(_data, 0x28A, value, true); Modified = true; } }

    public bool WorldIdle { get => _data[0x41E] != 0; set { _data[0x41E] = (byte)(value ? 1 : 0); Modified = true; } }
    public byte MusicVol { get => _data[0x41F]; set { _data[0x41F] = value; Modified = true; } }
    public byte SoundVol { get => _data[0x420]; set { _data[0x420] = value; Modified = true; } }
    public bool Vibration { get => _data[0x421] != 0; set { _data[0x421] = (byte)(value ? 1 : 0); Modified = true; } }
    public bool Widescreen { get => _data[0x422] != 0; set { _data[0x422] = (byte)(value ? 1 : 0); Modified = true; } }
    public bool DeFlicker { get => _data[0x423] != 0; set { _data[0x423] = (byte)(value ? 1 : 0); Modified = true; } }
    public byte SoundMode { get => _data[0x424]; set { _data[0x424] = value; Modified = true; } }
    public bool PUFT { get => _data[0x425] != 0; set { _data[0x425] = (byte)(value ? 1 : 0); Modified = true; } }
    public byte Costume { get => _data[0x426]; set { _data[0x426] = value; _data[7] = value; Modified = true; } }
    public byte Difficulty { get => _data[0x427]; set { _data[0x427] = value; Modified = true; } }
    public bool EndGame { get => _data[0x428] != 0; set { _data[0x428] = (byte)(value ? 1 : 0); Modified = true; } }

    public string Checksum => SaveFile.ComputeChecksum(_data[..^4]).ToString("X8");

    // --- Load ---
    /// <summary>Full path of the file currently in _data.</summary>
    public string DataPath { get; private set; } = "";

    /// <summary>Human-readable reason the last Load failed.</summary>
    public string LastError { get; private set; } = "";

    // Smallest files that hold every offset this editor touches (real files are larger)
    private const int MinSlotSize = 0x430;
    private const int MinMasterSize = 0x44;

    public bool Load(string folder, int slot = -1)
    {
        LastError = "";
        string masterPath = Path.Combine(folder, "MASTER.BIN");
        if (!File.Exists(masterPath))
        {
            LastError = $"MASTER.BIN not found in {folder}";
            return false;
        }

        byte[] master = File.ReadAllBytes(masterPath);
        if (master.Length < MinMasterSize)
        {
            LastError = $"MASTER.BIN is only {master.Length} bytes (expected at least {MinMasterSize}). Is this the right game?";
            return false;
        }

        if (slot == -1)
        {
            _master = master;
            SaveFolder = folder;
            SlotNum = -1;
            Filename = "MASTER.BIN";
            DataPath = masterPath;
            _data = _master;
            Modified = false;
            return true;
        }

        string fileName = $"DATA0{slot}.BIN";
        string? dataPath = FindSlotFile(folder, fileName);
        if (dataPath is null)
        {
            LastError = $"Slot {slot + 1} is empty: {fileName} was not found next to MASTER.BIN " +
                        "or in the neighbouring save folders.";
            return false;   // keep the previously loaded data intact
        }

        byte[] data = File.ReadAllBytes(dataPath);
        if (data.Length < MinSlotSize)
        {
            LastError = $"{fileName} is only {data.Length} bytes (expected at least {MinSlotSize}). " +
                        "It is truncated or not a slot file for this game.";
            return false;
        }

        _master = master;
        _data = data;
        SaveFolder = folder;
        SlotNum = slot;
        Filename = fileName;
        DataPath = dataPath;
        Modified = false;
        return true;
    }

    /// <summary>
    /// Looks for a slot file next to MASTER.BIN first, then in sibling folders of
    /// the same game (RPCS3 can store each PS3 save slot in its own savedata folder).
    /// </summary>
    private static string? FindSlotFile(string folder, string fileName)
    {
        string direct = Path.Combine(folder, fileName);
        if (File.Exists(direct)) return direct;

        var dir = new DirectoryInfo(folder);
        var parent = dir.Parent;
        if (parent is null) return null;

        // Sibling folders that share the title-ID prefix (e.g. BCUS98229...)
        string prefix = dir.Name.Length >= 9 ? dir.Name[..9] : dir.Name;
        try
        {
            foreach (var sibling in parent.EnumerateDirectories(prefix + "*"))
            {
                string candidate = Path.Combine(sibling.FullName, fileName);
                if (File.Exists(candidate)) return candidate;
            }
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
        return null;
    }

    // --- Save ---
    public bool Save()
    {
        SaveIO.BeginAction();
        if (IsMaster)
        {
            SaveIO.Write(Path.Combine(SaveFolder, "MASTER.BIN"), _data);
            Modified = false;
            return true;
        }

        // Recompute & write checksum
        uint csum = SaveFile.ComputeChecksum(_data[..^4]);
        SaveFile.WriteUInt32(_data, _data.Length - 4, csum, true);

        SaveIO.Write(DataPath, _data);

        // Update this slot's 16-byte record in MASTER.BIN. Layout (checked against
        // files written by the game): +0 slot index, +4 magic CAFEBAD1,
        // +8 play time, +0xD progress (non-zero = slot in use), +0xE difficulty.
        int rec = 16 * SlotNum;
        SaveFile.WriteUInt32(_master, rec + 4, 0xCAFEBAD1, true);
        Array.Copy(_data, 0x6A, _master, rec + 8, 4);
        if (_master[rec + 0xD] == 0) _master[rec + 0xD] = 1;
        _master[rec + 0xE] = _data[0x427];   // difficulty

        SaveIO.Write(Path.Combine(SaveFolder, "MASTER.BIN"), _master);
        Modified = false;
        return true;
    }

    // --- New Game (reset slot) ---
    /// <summary>Why <paramref name="blankSave"/> can't be used for New Game, or null if it can.</summary>
    public string? TemplateProblem(byte[] blankSave)
    {
        if (IsMaster) return "Select a slot first.";
        if (blankSave.Length != _data.Length || !blankSave.AsSpan().ContainsAnyExcept((byte)0))
            return "New Game is unavailable: the bundled blank-save template is not a valid " +
                   $"slot file ({blankSave.Length} bytes, this slot is {_data.Length} bytes). " +
                   "Nothing was changed.";
        return null;
    }

    public bool NewGame(byte[] blankSave)
    {
        LastError = "";
        if (IsMaster) { LastError = "Select a slot first."; return false; }

        // The bundled templates must be real slot files: same size as the game's own
        // slots and not empty. (The previous templates were 1064 zero bytes, which
        // destroyed the slot.)
        string? problem = TemplateProblem(blankSave);
        if (problem is not null) { LastError = problem; return false; }

        SaveIO.BeginAction();
        blankSave = (byte[])blankSave.Clone();
        uint csum = SaveFile.ComputeChecksum(blankSave.AsSpan(0, blankSave.Length - 4));
        SaveFile.WriteUInt32(blankSave, blankSave.Length - 4, csum, true);
        SaveIO.Write(DataPath, blankSave);

        // Reset this slot's MASTER.BIN record (same layout as in Save)
        int rec = 16 * SlotNum;
        SaveFile.WriteUInt32(_master, rec + 4, 0xCAFEBAD1, true);
        SaveFile.WriteUInt32(_master, rec + 8, 0, true);
        _master[rec + 0xD] = 1;
        SaveIO.Write(Path.Combine(SaveFolder, "MASTER.BIN"), _master);

        return Load(SaveFolder, SlotNum);
    }

    // --- Make all movies skippable ---
    public void MakeMoviesSkippable(string[] movieNames)
    {
        MoviesSeen = (short)movieNames.Length;
        int offset = 0x28E;
        foreach (string name in movieNames)
        {
            if (string.IsNullOrWhiteSpace(name)) continue;
            uint csum = SaveFile.ComputeMovieChecksum(name.Trim());
            SaveFile.WriteUInt32(_data, offset, csum, true);
            offset += 4;
        }
        Modified = true;
    }
}