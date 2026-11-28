using System;
using System.Collections.Generic;
using System.Linq;

namespace FrozenSignal.Core
{
    /// <summary>Story flags. Each one marks something the player has done.</summary>
    public static class Flags
    {
        // Chapter 1
        public const string ToolboxOiled = "c1_toolbox_oiled";
        public const string ToolboxOpened = "c1_toolbox_opened";
        public const string SeatOpened = "c1_seat_opened";
        public const string PanelThawed = "c1_panel_thawed";
        public const string BucketThawed = "c1_bucket_thawed";
        public const string DoorCodeSolved = "c1_door_code";
        public const string ReadManifest = "c1_read_manifest";
        public const string ReadDutyBoard = "c1_read_duty";
        public const string Chapter1Done = "c1_done";
        // Chapter 2
        public const string FuelLineSolved = "c2_fuel_line";
        public const string FusesSolved = "c2_fuses";
        public const string ValvesSolved = "c2_valves";
        public const string GeneratorStarted = "c2_generator";
        public const string LockerThawed = "c2_locker_thawed";
        public const string NotebookTaken = "c2_notebook";
        public const string Chapter2Done = "c2_done";
    }

    /// <summary>Serializable snapshot. Kept to plain fields and lists so Unity's JsonUtility can handle it.</summary>
    [Serializable]
    public sealed class SaveData
    {
        public int version = 1;
        public int chapter = 1;
        public List<string> flags = new List<string>();
        public List<string> items = new List<string>();
        public List<string> poweredZones = new List<string>();
        public List<int> diaryPages = new List<int>();
        public List<string> hintKeys = new List<string>();
        public List<int> hintLevels = new List<int>();
    }

    public sealed class GameState
    {
        public const int TotalDiaryPages = 12;

        public int Chapter { get; set; } = 1;
        public Inventory Inventory { get; } = new Inventory();
        private readonly HashSet<string> _flags = new HashSet<string>();
        private readonly SortedSet<int> _diaryPages = new SortedSet<int>();
        private readonly Dictionary<string, int> _hintLevels = new Dictionary<string, int>();

        public event Action<string> FlagSet;
        public event Action<int> DiaryPageFound;

        public bool Has(string flag) => _flags.Contains(flag);

        public bool Set(string flag)
        {
            if (!_flags.Add(flag)) return false;
            FlagSet?.Invoke(flag);
            return true;
        }

        public IReadOnlyCollection<int> DiaryPages => _diaryPages;

        public bool AddDiaryPage(int page)
        {
            if (page < 1 || page > TotalDiaryPages || !_diaryPages.Add(page)) return false;
            DiaryPageFound?.Invoke(page);
            return true;
        }

        /// <summary>The hidden "true" ending needs every torn page of Amara's diary.</summary>
        public bool TrueEndingUnlocked => _diaryPages.Count == TotalDiaryPages;

        public int HintLevel(string puzzleId) => _hintLevels.TryGetValue(puzzleId, out var l) ? l : 0;

        /// <summary>Reveals the next hint level (max 3). Returns the new level.</summary>
        public int RevealHint(string puzzleId)
        {
            int next = Math.Min(3, HintLevel(puzzleId) + 1);
            _hintLevels[puzzleId] = next;
            return next;
        }

        public SaveData ToSave(PowerGrid grid)
        {
            var s = new SaveData
            {
                chapter = Chapter,
                flags = _flags.OrderBy(f => f).ToList(),
                items = Inventory.Items.ToList(),
                poweredZones = grid != null ? grid.PoweredZoneIds() : new List<string>(),
                diaryPages = _diaryPages.ToList(),
            };
            foreach (var kv in _hintLevels) { s.hintKeys.Add(kv.Key); s.hintLevels.Add(kv.Value); }
            return s;
        }

        public void Load(SaveData s)
        {
            Chapter = s.chapter;
            _flags.Clear(); foreach (var f in s.flags) _flags.Add(f);
            _diaryPages.Clear(); foreach (var p in s.diaryPages) _diaryPages.Add(p);
            _hintLevels.Clear();
            for (int i = 0; i < Math.Min(s.hintKeys.Count, s.hintLevels.Count); i++) _hintLevels[s.hintKeys[i]] = s.hintLevels[i];
            Inventory.Restore(s.items);
        }
    }
}
