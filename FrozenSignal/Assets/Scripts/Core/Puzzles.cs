using System;
using System.Collections.Generic;
using System.Linq;

namespace FrozenSignal.Core
{
    /// <summary>A keypad or combination lock. Accepts digits or any symbol strings.</summary>
    public sealed class CodeLock
    {
        private readonly string[] _solution;
        private readonly List<string> _entered = new List<string>();
        public bool Solved { get; private set; }
        public int Length => _solution.Length;
        public IReadOnlyList<string> Entered => _entered;

        public CodeLock(params string[] solution)
        {
            if (solution == null || solution.Length == 0) throw new ArgumentException("Empty solution");
            _solution = solution;
        }

        /// <summary>Convenience for numeric codes: "7309" -> 7,3,0,9.</summary>
        public static CodeLock Digits(string code) => new CodeLock(code.Select(c => c.ToString()).ToArray());

        public void Press(string symbol)
        {
            if (Solved || _entered.Count >= _solution.Length) return;
            _entered.Add(symbol);
        }

        public void Backspace() { if (!Solved && _entered.Count > 0) _entered.RemoveAt(_entered.Count - 1); }
        public void Clear() { if (!Solved) _entered.Clear(); }

        /// <summary>Checks the entered code. A wrong code clears the entry.</summary>
        public bool Submit()
        {
            if (Solved) return true;
            if (_entered.SequenceEqual(_solution)) { Solved = true; return true; }
            _entered.Clear();
            return false;
        }
    }

    /// <summary>
    /// Chapter 2 pressure valves: each valve turn raises two gauges by one step (wrapping).
    /// Solved when every gauge sits in the green band.
    /// </summary>
    public sealed class ValvePuzzle
    {
        public const int Steps = 5;          // gauge positions 0..4
        public const int Green = 2;          // the middle position is the green band
        // Valve i moves gauges listed in Links[i]. Matrix determinant is 2, invertible mod 5, so any start is solvable.
        public static readonly int[][] Links = { new[] { 0, 1 }, new[] { 1, 2 }, new[] { 2, 0 } };

        private readonly int[] _gauges;
        public IReadOnlyList<int> Gauges => _gauges;
        public bool Solved => _gauges.All(g => g == Green);
        public int Turns { get; private set; }

        public ValvePuzzle(int g0 = 0, int g1 = 3, int g2 = 1) { _gauges = new[] { g0, g1, g2 }; }

        public void Turn(int valve)
        {
            if (Solved) return;
            foreach (var g in Links[valve]) _gauges[g] = (_gauges[g] + 1) % Steps;
            Turns++;
        }

        /// <summary>Number of turns each valve needs from the current state (used for the level-3 hint).</summary>
        public int[] Solve()
        {
            for (int a = 0; a < Steps; a++)
                for (int b = 0; b < Steps; b++)
                    for (int c = 0; c < Steps; c++)
                    {
                        var g = (int[])_gauges.Clone();
                        int[] counts = { a, b, c };
                        for (int v = 0; v < 3; v++)
                            foreach (var idx in Links[v]) g[idx] = (g[idx] + counts[v]) % Steps;
                        if (g.All(x => x == Green)) return counts;
                    }
            return null;
        }
    }

    [Flags]
    public enum Side { None = 0, N = 1, E = 2, S = 4, W = 8 }

    public enum PipeKind { Empty, Straight, Corner, Tee, Cross, Source, Sink }

    /// <summary>Rotate-the-tiles pipe puzzle (fuel line in chapter 2).</summary>
    public sealed class PipePuzzle
    {
        public sealed class Tile
        {
            public PipeKind Kind;
            public int Rotation; // quarter turns clockwise
            public bool Fixed;   // source/sink can't be rotated
            public Side Openings => Rotate(BaseOpenings(Kind), Rotation);
        }

        public int Width { get; }
        public int Height { get; }
        private readonly Tile[,] _tiles;
        public Tile this[int x, int y] => _tiles[x, y];

        public PipePuzzle(int width, int height)
        {
            Width = width; Height = height;
            _tiles = new Tile[width, height];
            for (int x = 0; x < width; x++) for (int y = 0; y < height; y++) _tiles[x, y] = new Tile();
        }

        public void Set(int x, int y, PipeKind kind, int rotation = 0, bool isFixed = false)
        {
            _tiles[x, y] = new Tile { Kind = kind, Rotation = ((rotation % 4) + 4) % 4, Fixed = isFixed || kind == PipeKind.Source || kind == PipeKind.Sink };
        }

        public bool RotateTile(int x, int y)
        {
            var t = _tiles[x, y];
            if (t.Fixed || t.Kind == PipeKind.Empty) return false;
            t.Rotation = (t.Rotation + 1) % 4;
            return true;
        }

        public static Side BaseOpenings(PipeKind kind)
        {
            switch (kind)
            {
                case PipeKind.Straight: return Side.N | Side.S;
                case PipeKind.Corner: return Side.N | Side.E;
                case PipeKind.Tee: return Side.N | Side.E | Side.S;
                case PipeKind.Cross: return Side.N | Side.E | Side.S | Side.W;
                case PipeKind.Source: return Side.E;
                case PipeKind.Sink: return Side.W;
                default: return Side.None;
            }
        }

        public static Side Rotate(Side s, int quarterTurns)
        {
            int bits = (int)s;
            for (int i = 0; i < ((quarterTurns % 4) + 4) % 4; i++)
                bits = ((bits << 1) | (bits >> 3)) & 0xF; // N->E->S->W->N
            return (Side)bits;
        }

        private static Side Opposite(Side s)
        {
            switch (s) { case Side.N: return Side.S; case Side.S: return Side.N; case Side.E: return Side.W; default: return Side.E; }
        }

        /// <summary>Cells reachable from the source through matching openings. y grows downward (row 0 is the top).</summary>
        public HashSet<(int, int)> FlowFromSource()
        {
            var seen = new HashSet<(int, int)>();
            var queue = new Queue<(int, int)>();
            for (int x = 0; x < Width; x++) for (int y = 0; y < Height; y++)
                if (_tiles[x, y].Kind == PipeKind.Source) { queue.Enqueue((x, y)); seen.Add((x, y)); }

            while (queue.Count > 0)
            {
                var (x, y) = queue.Dequeue();
                var open = _tiles[x, y].Openings;
                foreach (var dir in new[] { Side.N, Side.E, Side.S, Side.W })
                {
                    if ((open & dir) == 0) continue;
                    int nx = x + (dir == Side.E ? 1 : dir == Side.W ? -1 : 0);
                    int ny = y + (dir == Side.S ? 1 : dir == Side.N ? -1 : 0);
                    if (nx < 0 || ny < 0 || nx >= Width || ny >= Height || seen.Contains((nx, ny))) continue;
                    if ((_tiles[nx, ny].Openings & Opposite(dir)) == 0) continue;
                    seen.Add((nx, ny)); queue.Enqueue((nx, ny));
                }
            }
            return seen;
        }

        public bool Solved
        {
            get
            {
                var flow = FlowFromSource();
                for (int x = 0; x < Width; x++) for (int y = 0; y < Height; y++)
                    if (_tiles[x, y].Kind == PipeKind.Sink && !flow.Contains((x, y))) return false;
                return true;
            }
        }

        /// <summary>The chapter 2 fuel line: tank on the left, generator on the right, 4x3 grid, scrambled.</summary>
        public static PipePuzzle Chapter2FuelLine()
        {
            var p = new PipePuzzle(4, 3);
            // Solution path: source(0,0) -> (1,0) corner down -> (1,1) straight -> (1,2) corner right
            //   -> (2,2) straight horizontal -> (3,2) sink. Other tiles are decoys.
            p.Set(0, 0, PipeKind.Source);
            p.Set(1, 0, PipeKind.Corner, 0);      // needs W|S (rotation 2)
            p.Set(2, 0, PipeKind.Straight, 0);
            p.Set(3, 0, PipeKind.Corner, 1);
            p.Set(0, 1, PipeKind.Corner, 3);
            p.Set(1, 1, PipeKind.Straight, 1);    // needs vertical
            p.Set(2, 1, PipeKind.Tee, 0);
            p.Set(3, 1, PipeKind.Straight, 0);
            p.Set(0, 2, PipeKind.Straight, 0);
            p.Set(1, 2, PipeKind.Corner, 2);      // needs N|E
            p.Set(2, 2, PipeKind.Straight, 0);    // needs horizontal
            p.Set(3, 2, PipeKind.Sink);
            return p;
        }
    }

    /// <summary>Fuse panel: each slot needs a specific rating.</summary>
    public sealed class FuseBox
    {
        private readonly int[] _required;
        private readonly int?[] _installed;
        public IReadOnlyList<int> Required => _required;
        public IReadOnlyList<int?> Installed => _installed;

        public FuseBox(int[] required, int?[] installed)
        {
            _required = required; _installed = installed;
        }

        public bool SlotOk(int i) => _installed[i] == _required[i];
        public bool Solved => Enumerable.Range(0, _required.Length).All(SlotOk);

        public int? Remove(int slot) { var f = _installed[slot]; _installed[slot] = null; return f; }

        public bool Insert(int slot, int rating)
        {
            if (_installed[slot].HasValue) return false;
            _installed[slot] = rating; return true;
        }

        public void Swap(int a, int b) { var t = _installed[a]; _installed[a] = _installed[b]; _installed[b] = t; }
    }
}
