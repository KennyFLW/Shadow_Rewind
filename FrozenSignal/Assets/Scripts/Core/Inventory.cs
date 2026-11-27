using System;
using System.Collections.Generic;

namespace FrozenSignal.Core
{
    public sealed class ItemDef
    {
        public string Id { get; }
        public string Name { get; }
        public string Description { get; }
        public ItemDef(string id, string name, string description) { Id = id; Name = name; Description = description; }
    }

    /// <summary>All items in the game. Text is Vietnamese because that is the launch language.</summary>
    public static class ItemDb
    {
        private static readonly Dictionary<string, ItemDef> Items = new Dictionary<string, ItemDef>();

        static ItemDb()
        {
            // Chapter 1
            Add(Ids.OilCan, "Bình dầu máy", "Dầu bôi trơn. Hữu ích với những thứ bị gỉ.");
            Add(Ids.HeatGunEmpty, "Súng nhiệt (hết pin)", "Súng khò nhiệt cầm tay. Khe pin đang trống.");
            Add(Ids.Battery, "Pin sạc", "Pin lithium dự phòng của xe trượt tuyết.");
            Add(Ids.HeatGun, "Súng nhiệt", "Đã lắp pin. Có thể làm tan băng.");
            // Chapter 2
            Add(Ids.Fuse30A, "Cầu chì 30A", "Cầu chì dự phòng, ghi '30A'.");
            Add(Ids.CrankHandle, "Tay quay", "Tay quay khởi động máy phát bằng tay.");
            Add(Ids.IngridNotebook, "Sổ của Ingrid", "Sổ ghi chép khoan băng của Ingrid Solberg.");
        }

        private static void Add(string id, string name, string desc) => Items[id] = new ItemDef(id, name, desc);
        public static ItemDef Get(string id) => Items.TryGetValue(id, out var d) ? d : new ItemDef(id, id, "");

        public static class Ids
        {
            public const string OilCan = "oil_can";
            public const string HeatGunEmpty = "heat_gun_empty";
            public const string Battery = "battery";
            public const string HeatGun = "heat_gun";
            public const string Fuse30A = "fuse_30a";
            public const string CrankHandle = "crank_handle";
            public const string IngridNotebook = "ingrid_notebook";
        }
    }

    /// <summary>Two items combined in the inventory produce a third.</summary>
    public static class Recipes
    {
        private static readonly Dictionary<(string, string), string> Table = new Dictionary<(string, string), string>
        {
            { (ItemDb.Ids.HeatGunEmpty, ItemDb.Ids.Battery), ItemDb.Ids.HeatGun },
        };

        public static string Combine(string a, string b)
        {
            if (Table.TryGetValue((a, b), out var r)) return r;
            if (Table.TryGetValue((b, a), out r)) return r;
            return null;
        }
    }

    public sealed class Inventory
    {
        private readonly List<string> _items = new List<string>();
        public IReadOnlyList<string> Items => _items;
        public string Selected { get; private set; }
        public event Action Changed;

        public bool Has(string id) => _items.Contains(id);

        public void Add(string id)
        {
            if (_items.Contains(id)) return;
            _items.Add(id); Changed?.Invoke();
        }

        public bool Remove(string id)
        {
            if (!_items.Remove(id)) return false;
            if (Selected == id) Selected = null;
            Changed?.Invoke();
            return true;
        }

        public void Select(string id)
        {
            Selected = (id != null && _items.Contains(id) && Selected != id) ? id : null;
            Changed?.Invoke();
        }

        /// <summary>Combine two held items. Returns the new item id, or null if they don't go together.</summary>
        public string TryCombine(string a, string b)
        {
            if (a == b || !Has(a) || !Has(b)) return null;
            var result = Recipes.Combine(a, b);
            if (result == null) return null;
            int index = Math.Min(_items.IndexOf(a), _items.IndexOf(b));
            _items.Remove(a); _items.Remove(b);
            _items.Insert(Math.Min(index, _items.Count), result);
            Selected = null;
            Changed?.Invoke();
            return result;
        }

        public void Restore(IEnumerable<string> ids)
        {
            _items.Clear(); _items.AddRange(ids); Selected = null; Changed?.Invoke();
        }
    }
}
