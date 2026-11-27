using System;
using System.Collections.Generic;
using System.Linq;

namespace FrozenSignal.Core
{
    /// <summary>What a zone needs power for. Purely descriptive, shown in the power panel.</summary>
    public enum PowerUse { Light, Heat, Door, Machine, Camera, Comms }

    public enum PowerResult { Ok, AlreadyInState, NotEnoughCapacity, LockedByArgus, UnknownZone }

    public sealed class PowerZone
    {
        public string Id { get; }
        public string DisplayName { get; }
        public PowerUse Use { get; }
        /// <summary>How many generator slots this zone consumes (the comms room costs 2).</summary>
        public int Cost { get; }
        public bool Powered { get; internal set; }
        /// <summary>ARGUS can lock a zone so the player can neither switch it on nor off.</summary>
        public bool LockedByArgus { get; internal set; }

        public PowerZone(string id, string displayName, PowerUse use, int cost = 1)
        {
            if (cost < 1) throw new ArgumentOutOfRangeException(nameof(cost));
            Id = id; DisplayName = displayName; Use = use; Cost = cost;
        }
    }

    /// <summary>
    /// The station generator: a fixed number of slots shared between zones.
    /// This is the signature mechanic of the game.
    /// </summary>
    public sealed class PowerGrid
    {
        private readonly Dictionary<string, PowerZone> _zones = new Dictionary<string, PowerZone>();
        private readonly List<string> _order = new List<string>();

        public int Capacity { get; private set; }
        public event Action<PowerZone> ZoneChanged;
        public event Action CapacityChanged;

        public PowerGrid(int capacity) { Capacity = capacity; }

        public IEnumerable<PowerZone> Zones => _order.Select(id => _zones[id]);
        public int Used => _zones.Values.Where(z => z.Powered).Sum(z => z.Cost);
        public int Free => Capacity - Used;

        public PowerZone AddZone(PowerZone zone)
        {
            if (_zones.ContainsKey(zone.Id)) throw new ArgumentException("Duplicate zone " + zone.Id);
            _zones[zone.Id] = zone; _order.Add(zone.Id);
            return zone;
        }

        public bool HasZone(string id) => _zones.ContainsKey(id);
        public PowerZone Get(string id) => _zones.TryGetValue(id, out var z) ? z : null;
        public bool IsPowered(string id) => _zones.TryGetValue(id, out var z) && z.Powered;

        public void SetCapacity(int capacity)
        {
            Capacity = capacity;
            // Shed load from the most recently added zones until we fit again.
            for (int i = _order.Count - 1; i >= 0 && Used > Capacity; i--)
            {
                var z = _zones[_order[i]];
                if (z.Powered && !z.LockedByArgus) { z.Powered = false; ZoneChanged?.Invoke(z); }
            }
            CapacityChanged?.Invoke();
        }

        public PowerResult TurnOn(string id)
        {
            if (!_zones.TryGetValue(id, out var z)) return PowerResult.UnknownZone;
            if (z.LockedByArgus) return PowerResult.LockedByArgus;
            if (z.Powered) return PowerResult.AlreadyInState;
            if (Free < z.Cost) return PowerResult.NotEnoughCapacity;
            z.Powered = true; ZoneChanged?.Invoke(z);
            return PowerResult.Ok;
        }

        public PowerResult TurnOff(string id)
        {
            if (!_zones.TryGetValue(id, out var z)) return PowerResult.UnknownZone;
            if (z.LockedByArgus) return PowerResult.LockedByArgus;
            if (!z.Powered) return PowerResult.AlreadyInState;
            z.Powered = false; ZoneChanged?.Invoke(z);
            return PowerResult.Ok;
        }

        public PowerResult Toggle(string id) => IsPowered(id) ? TurnOff(id) : TurnOn(id);

        /// <summary>ARGUS forces a zone into a state and locks it (used from chapter 2 and in chapters 9/12).</summary>
        public void ArgusForce(string id, bool powered, bool locked)
        {
            if (!_zones.TryGetValue(id, out var z)) return;
            z.Powered = powered; z.LockedByArgus = locked;
            ZoneChanged?.Invoke(z);
        }

        public void ArgusRelease(string id)
        {
            if (!_zones.TryGetValue(id, out var z)) return;
            z.LockedByArgus = false;
            if (Used > Capacity && z.Powered) z.Powered = false;
            ZoneChanged?.Invoke(z);
        }

        public List<string> PoweredZoneIds() => _order.Where(id => _zones[id].Powered).ToList();

        public void RestorePowered(IEnumerable<string> ids)
        {
            foreach (var z in _zones.Values) z.Powered = false;
            foreach (var id in ids)
                if (_zones.TryGetValue(id, out var z) && Free >= z.Cost) z.Powered = true;
            foreach (var z in _zones.Values) ZoneChanged?.Invoke(z);
        }
    }
}
