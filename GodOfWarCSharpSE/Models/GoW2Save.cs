namespace GodOfWarCSharpSE.Models;

public class GoW2Save
{
    private byte[] _data = [];
    private byte[] _master = [];
    public string SaveFolder { get; set; } = "";
    public string Filename { get; set; } = "";
    public int SlotNum { get; set; } = -1;
    public bool Modified { get; set; }
    public bool IsMaster => SlotNum == -1;

    // --- Master flags ---
    public bool CyclopsEyesMaster { get => (_master[0xA2] & 1) == 1; set { _master[0xA2] = (byte)((_master[0xA2] & ~1) | (value ? 1 : 0)); Modified = true; } }
    public bool BeatEMaster { get => (_master[0xA3] & 1) == 1; set { _master[0xA3] = (byte)((_master[0xA3] & ~1) | (value ? 1 : 0)); Modified = true; } }
    public bool BeatNMaster { get => (_master[0xA3] & 2) == 2; set { _master[0xA3] = (byte)((_master[0xA3] & ~2) | (value ? 2 : 0)); Modified = true; } }
    public bool BeatHMaster { get => (_master[0xA3] & 4) == 4; set { _master[0xA3] = (byte)((_master[0xA3] & ~4) | (value ? 4 : 0)); Modified = true; } }
    public bool BeatVHMaster { get => (_master[0xA3] & 8) == 8; set { _master[0xA3] = (byte)((_master[0xA3] & ~8) | (value ? 8 : 0)); Modified = true; } }
    public bool MortalRankMaster { get => (_master[0xA3] & 16) == 16; set { _master[0xA3] = (byte)((_master[0xA3] & ~16) | (value ? 16 : 0)); Modified = true; } }
    public bool SpartanRankMaster { get => (_master[0xA3] & 32) == 32; set { _master[0xA3] = (byte)((_master[0xA3] & ~32) | (value ? 32 : 0)); Modified = true; } }
    public bool GodRankMaster { get => (_master[0xA3] & 64) == 64; set { _master[0xA3] = (byte)((_master[0xA3] & ~64) | (value ? 64 : 0)); Modified = true; } }
    public bool TitanRankMaster { get => (_master[0xA3] & 128) == 128; set { _master[0xA3] = (byte)((_master[0xA3] & ~128) | (value ? 128 : 0)); Modified = true; } }

    // --- Slot data ---
    // Byte 230 is a second costume byte that the game doesn't always keep equal to
    // byte 7, so it is only touched when the costume is actually changed.
    public byte Costume { get => _data[7]; set { if (value == _data[7]) return; _data[7] = value; _data[230] = value; Modified = true; } }

    public string Wad1 { get => SaveFile.ReadAscii(_data, 8, 16); set { SaveFile.WriteAscii(_data, 8, value, 16); Modified = true; } }
    public bool Wad1Active { get => _data[28] != 0; set { _data[28] = (byte)(value ? 1 : 0); Modified = true; } }
    public string Wad2 { get => SaveFile.ReadAscii(_data, 29, 16); set { SaveFile.WriteAscii(_data, 29, value, 16); Modified = true; } }
    public bool Wad2Active { get => _data[49] != 0; set { _data[49] = (byte)(value ? 1 : 0); Modified = true; } }

    public float XPos { get => SaveFile.ReadSingle(_data, 0x76, true); set { SaveFile.WriteSingle(_data, 0x76, value, true); Modified = true; } }
    public float Height { get => SaveFile.ReadSingle(_data, 0x7A, true); set { SaveFile.WriteSingle(_data, 0x7A, value, true); Modified = true; } }
    public float YPos { get => SaveFile.ReadSingle(_data, 0x7E, true); set { SaveFile.WriteSingle(_data, 0x7E, value, true); Modified = true; } }

    // Only rewritten when toggled: the game uses several "swimming" values (1-3)
    public bool Swimming { get => _data[144] > 0 && _data[144] < 4; set { if (value == Swimming) return; _data[144] = (byte)(value ? 2 : 0); Modified = true; } }

    // Unlocks
    public bool BoOUnl { get => (_data[155] & 1) != 0; set { _data[155] = (byte)((_data[155] & ~1) | (value ? 1 : 0)); Modified = true; } }
    public bool UnkUnl1_02 { get => (_data[155] & 2) != 0; set { _data[155] = (byte)((_data[155] & ~2) | (value ? 2 : 0)); Modified = true; } }
    public bool UrnGaiaAcq { get => (_data[155] & 4) != 0; set { _data[155] = (byte)((_data[155] & ~4) | (value ? 4 : 0)); Modified = true; } }
    public bool UrnGorgonAcq { get => (_data[155] & 8) != 0; set { _data[155] = (byte)((_data[155] & ~8) | (value ? 8 : 0)); Modified = true; } }
    public bool UrnOlympusAcq { get => (_data[155] & 16) != 0; set { _data[155] = (byte)((_data[155] & ~16) | (value ? 16 : 0)); Modified = true; } }
    public bool UrnPrometheusAcq { get => (_data[155] & 32) != 0; set { _data[155] = (byte)((_data[155] & ~32) | (value ? 32 : 0)); Modified = true; } }
    public bool UrnFatesAcq { get => (_data[155] & 64) != 0; set { _data[155] = (byte)((_data[155] & ~64) | (value ? 64 : 0)); Modified = true; } }
    public bool UrnPoseidonAcq { get => (_data[155] & 128) != 0; set { _data[155] = (byte)((_data[155] & ~128) | (value ? 128 : 0)); Modified = true; } }

    public bool UnkUnl2_01 { get => (_data[156] & 1) != 0; set { _data[156] = (byte)((_data[156] & ~1) | (value ? 1 : 0)); Modified = true; } }
    public bool RageAcq { get => (_data[156] & 2) != 0; set { _data[156] = (byte)((_data[156] & ~2) | (value ? 2 : 0)); Modified = true; } }
    public bool AmuletAcq { get => (_data[156] & 4) != 0; set { _data[156] = (byte)((_data[156] & ~4) | (value ? 4 : 0)); Modified = true; } }
    public bool UnkUnl2_08 { get => (_data[156] & 8) != 0; set { _data[156] = (byte)((_data[156] & ~8) | (value ? 8 : 0)); Modified = true; } }
    public bool UnkUnl2_10 { get => (_data[156] & 16) != 0; set { _data[156] = (byte)((_data[156] & ~16) | (value ? 16 : 0)); Modified = true; } }
    public bool SoDUnl { get => (_data[156] & 32) != 0; set { _data[156] = (byte)((_data[156] & ~32) | (value ? 32 : 0)); Modified = true; } }
    public bool BHUnl { get => (_data[156] & 64) != 0; set { _data[156] = (byte)((_data[156] & ~64) | (value ? 64 : 0)); Modified = true; } }
    public bool EHAcq { get => (_data[156] & 128) != 0; set { _data[156] = (byte)((_data[156] & ~128) | (value ? 128 : 0)); Modified = true; } }

    public bool UnkUnl3_80 { get => (_data[157] & 128) != 0; set { _data[157] = (byte)((_data[157] & ~128) | (value ? 128 : 0)); Modified = true; } }
    public bool WingsAcq { get => (_data[157] & 64) != 0; set { _data[157] = (byte)((_data[157] & ~64) | (value ? 64 : 0)); Modified = true; } }
    public bool AQAcq { get => (_data[157] & 32) != 0; set { _data[157] = (byte)((_data[157] & ~32) | (value ? 32 : 0)); Modified = true; } }
    public bool FleeceAcq { get => (_data[157] & 16) != 0; set { _data[157] = (byte)((_data[157] & ~16) | (value ? 16 : 0)); Modified = true; } }
    public bool UnkUnl3_08 { get => (_data[157] & 8) != 0; set { _data[157] = (byte)((_data[157] & ~8) | (value ? 8 : 0)); Modified = true; } }
    public bool TBAcq { get => (_data[157] & 4) != 0; set { _data[157] = (byte)((_data[157] & ~4) | (value ? 4 : 0)); Modified = true; } }
    public bool CRAcq { get => (_data[157] & 2) != 0; set { _data[157] = (byte)((_data[157] & ~2) | (value ? 2 : 0)); Modified = true; } }
    public bool PRAcq { get => (_data[157] & 1) != 0; set { _data[157] = (byte)((_data[157] & ~1) | (value ? 1 : 0)); Modified = true; } }

    // Stats
    public float Health { get => SaveFile.ReadSingle(_data, 0xA2, true); set { SaveFile.WriteSingle(_data, 0xA2, value, true); Modified = true; } }
    public float Magic { get => SaveFile.ReadSingle(_data, 0xA6, true); set { SaveFile.WriteSingle(_data, 0xA6, value, true); Modified = true; } }
    public float Item { get => SaveFile.ReadSingle(_data, 0xAA, true); set { SaveFile.WriteSingle(_data, 0xAA, value, true); Modified = true; } }
    public float Rage { get => SaveFile.ReadSingle(_data, 0xAE, true); set { SaveFile.WriteSingle(_data, 0xAE, value, true); Modified = true; } }
    public float MagicRegen { get => SaveFile.ReadSingle(_data, 0xB2, true); set { SaveFile.WriteSingle(_data, 0xB2, value, true); Modified = true; } }
    public int RedOrbs { get => SaveFile.ReadInt32(_data, 0xB6, true); set { SaveFile.WriteInt32(_data, 0xB6, value, true); Modified = true; } }

    public byte HealthExt { get => _data[204]; set { _data[204] = value; Modified = true; } }
    public byte MagicExt { get => _data[205]; set { _data[205] = value; Modified = true; } }
    public byte ItemExt { get => _data[206]; set { _data[206] = value; Modified = true; } }

    public byte BoALvl { get => (byte)(_data[207] + 1); set { _data[207] = (byte)(value - 1); Modified = true; } }
    public byte AQLvl { get => (byte)(_data[209] + 1); set { _data[209] = (byte)(value - 1); Modified = true; } }
    public byte CRLvl { get => (byte)(_data[210] + 1); set { _data[210] = (byte)(value - 1); Modified = true; } }
    public byte PRLvl { get => (byte)(_data[211] + 1); set { _data[211] = (byte)(value - 1); Modified = true; } }
    public byte TBLvl { get => (byte)(_data[212] + 1); set { _data[212] = (byte)(value - 1); Modified = true; } }
    public byte SoDLvl { get => (byte)(_data[213] + 1); set { _data[213] = (byte)(value - 1); Modified = true; } }
    public byte BHLvl { get => (byte)(_data[214] + 1); set { _data[214] = (byte)(value - 1); Modified = true; } }
    public byte EHLvl { get => (byte)(_data[215] + 1); set { _data[215] = (byte)(value - 1); Modified = true; } }
    public byte BoOLvl { get => (byte)(_data[216] + 1); set { _data[216] = (byte)(value - 1); Modified = true; } }

    // Selected weapon: 1=PR, 2=CR, 3=TB, 6=AQ, 16=EH, 14=SoD, 15=BH, 17=BoO.
    // The game keeps BOTH bytes filled: 217 = main weapon, 218 = second weapon
    // (real saves have e.g. 217=1, 218=17). Setting one group leaves the other alone;
    // the old setter cleared both and lost the second weapon on every save.
    public byte SelectedWeapon
    {
        get
        {
            byte v = _data[217];
            if (v != 0) return v;
            return _data[218];
        }
        set
        {
            if (value is 1 or 2 or 3 or 6 or 16) { if (_data[217] == value) return; _data[217] = value; }
            else if (value is 14 or 15 or 17) { if (_data[218] == value) return; _data[218] = value; }
            else return;
            Modified = true;
        }
    }

    public bool ForcedSubweapon { get => _data[219] != 0; set { _data[219] = (byte)(value ? 1 : 0); Modified = true; } }
    public byte GorgonEyes { get => _data[220]; set { _data[220] = value; Modified = true; } }
    public byte PhoenixFeathers { get => _data[221]; set { _data[221] = value; Modified = true; } }
    public byte CyclopsEyes { get => _data[226]; set { _data[226] = value; Modified = true; } }

    public string Camera { get => SaveFile.ReadAscii(_data, 246, 17); set { SaveFile.WriteAscii(_data, 246, value, 17); Modified = true; } }
    public string CamWad { get => SaveFile.ReadAscii(_data, 0x10E, 17); set { SaveFile.WriteAscii(_data, 0x10E, value, 17); Modified = true; } }

    public short MoviesSeen { get => SaveFile.ReadInt16(_data, 0x614, true); set { SaveFile.WriteInt16(_data, 0x614, value, true); Modified = true; } }
    public int SecondsPlayed { get => SaveFile.ReadInt32(_data, 0x83E, true); set { SaveFile.WriteInt32(_data, 0x83E, value, true); Modified = true; } }

    public bool Frozen { get => _data[2114] != 0; set { _data[2114] = (byte)(value ? 1 : 0); Modified = true; } }
    public byte Difficulty { get => _data[2115]; set { _data[2115] = value; Modified = true; } }
    public bool InfiniteHealth { get => _data[2116] != 0; set { _data[2116] = (byte)(value ? 1 : 0); Modified = true; } }
    public bool UrnOlympusActive { get => _data[2117] != 0; set { _data[2117] = (byte)(value ? 1 : 0); Modified = true; } }
    public bool UrnPrometheusActive { get => _data[2118] != 0; set { _data[2118] = (byte)(value ? 1 : 0); Modified = true; } }
    public bool UrnGorgonsActive { get => _data[2119] != 0; set { _data[2119] = (byte)(value ? 1 : 0); Modified = true; } }
    public bool UrnPoseidonActive { get => _data[2120] != 0; set { _data[2120] = (byte)(value ? 1 : 0); Modified = true; } }
    public bool UrnGaiaActive { get => _data[2121] != 0; set { _data[2121] = (byte)(value ? 1 : 0); Modified = true; } }
    public bool UrnFatesActive { get => _data[2122] != 0; set { _data[2122] = (byte)(value ? 1 : 0); Modified = true; } }
    public bool Bonus { get => _data[2124] != 0; set { _data[2124] = (byte)(value ? 1 : 0); Modified = true; } }
    public byte TimesSaved { get => _data[2197]; set { _data[2197] = value; Modified = true; } }

    public string Checksum => SaveFile.ComputeChecksum(_data[..^4]).ToString("X8");

    // --- Load ---
    /// <summary>Full path of the file currently in _data.</summary>
    public string DataPath { get; private set; } = "";

    /// <summary>Human-readable reason the last Load failed.</summary>
    public string LastError { get; private set; } = "";

    // Smallest files that hold every offset this editor touches (real files are larger)
    private const int MinSlotSize = 0x8A0;
    private const int MinMasterSize = 0xA4;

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
        if (IsMaster)
        {
            SaveIO.Write(Path.Combine(SaveFolder, "MASTER.BIN"), _data);
            Modified = false;
            return true;
        }

        uint csum = SaveFile.ComputeChecksum(_data[..^4]);
        SaveFile.WriteUInt32(_data, _data.Length - 4, csum, true);
        SaveIO.Write(DataPath, _data);

        // Update this slot's 16-byte record in MASTER.BIN. Layout (checked against
        // files written by the game): +0 slot index, +4 magic CAFEBAD4,
        // +8 play time, +0xD progress (non-zero = slot in use), +0xE difficulty, +0xF bonus.
        int rec = 16 * SlotNum;
        SaveFile.WriteUInt32(_master, rec + 4, 0xCAFEBAD4, true);
        Array.Copy(_data, 0x83E, _master, rec + 8, 4);
        if (_master[rec + 0xD] == 0) _master[rec + 0xD] = 1;
        _master[rec + 0xE] = _data[2115];   // difficulty
        _master[rec + 0xF] = _data[2124];   // bonus content

        SaveIO.Write(Path.Combine(SaveFolder, "MASTER.BIN"), _master);
        Modified = false;
        return true;
    }

    // --- New Game ---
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

        blankSave = (byte[])blankSave.Clone();
        uint csum = SaveFile.ComputeChecksum(blankSave.AsSpan(0, blankSave.Length - 4));
        SaveFile.WriteUInt32(blankSave, blankSave.Length - 4, csum, true);
        SaveIO.Write(DataPath, blankSave);

        // Reset this slot's MASTER.BIN record (same layout as in Save)
        int rec = 16 * SlotNum;
        SaveFile.WriteUInt32(_master, rec + 4, 0xCAFEBAD4, true);
        SaveFile.WriteUInt32(_master, rec + 8, 0, true);
        _master[rec + 0xD] = 1;
        SaveIO.Write(Path.Combine(SaveFolder, "MASTER.BIN"), _master);

        return Load(SaveFolder, SlotNum);
    }

    // --- Make all movies skippable ---
    public void MakeMoviesSkippable(string[] movieNames)
    {
        MoviesSeen = (short)movieNames.Length;
        int offset = 0x616;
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