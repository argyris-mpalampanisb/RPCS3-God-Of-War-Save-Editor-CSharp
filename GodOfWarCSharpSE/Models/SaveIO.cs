namespace GodOfWarCSharpSE.Models;

/// <summary>
/// All save-file writes go through here: the current file is backed up first,
/// then the new bytes are written to a temp file and moved over the original,
/// so a crash or a full disk never leaves a half-written save behind.
///
/// Backups are kept outside the RPCS3 save folder (extra files inside a PS3
/// save folder can confuse the game's file list):
///   ~/.local/share/GodOfWarCSharpSE/backups/&lt;save folder name&gt;/&lt;timestamp&gt;/&lt;file&gt;
/// </summary>
public static class SaveIO
{
    /// <summary>Backup location; the GOWSE_BACKUP_DIR environment variable overrides it (used by tests).</summary>
    public static string BackupRoot { get; } =
        Environment.GetEnvironmentVariable("GOWSE_BACKUP_DIR") is { Length: > 0 } custom
            ? custom
            : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                           "GodOfWarCSharpSE", "backups");

    /// <summary>Folder that received the most recent backup (empty if none yet).</summary>
    public static string LastBackupFolder { get; private set; } = "";

    // One backup folder per save action: every file written by one Save / New Game
    // click lands together, and the next action always gets a fresh folder.
    private static string _stamp = "";

    /// <summary>Call at the start of each save action (Save, New Game).</summary>
    public static void BeginAction() => _stamp = "";

    public static void Write(string path, byte[] data)
    {
        Backup(path);

        string tmp = path + ".tmp-gowse";
        File.WriteAllBytes(tmp, data);
        File.Move(tmp, path, overwrite: true);
    }

    /// <summary>Copies <paramref name="path"/> into the backup folder if it exists.</summary>
    public static void Backup(string path)
    {
        if (!File.Exists(path)) return;

        string saveFolderName = new DirectoryInfo(Path.GetDirectoryName(Path.GetFullPath(path))!).Name;
        if (_stamp.Length == 0)
        {
            // Unique per action, even for two actions in the same second
            string stamp = DateTime.Now.ToString("yyyyMMdd-HHmmss");
            string candidate = stamp;
            for (int n = 2; Directory.Exists(Path.Combine(BackupRoot, saveFolderName, candidate)); n++)
                candidate = $"{stamp}-{n}";
            _stamp = candidate;
        }
        string dir = Path.Combine(BackupRoot, saveFolderName, _stamp);
        Directory.CreateDirectory(dir);

        string dest = Path.Combine(dir, Path.GetFileName(path));
        // Keep the first (original) copy if the same file is written twice within one action
        if (!File.Exists(dest)) File.Copy(path, dest);
        LastBackupFolder = dir;
    }
}
