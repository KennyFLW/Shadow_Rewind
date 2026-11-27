using System;
using System.Collections.Generic;
using System.Linq;
using FrozenSignal.Core;

// Plain console test runner: no NuGet needed. Run with `dotnet run` from this folder.
static class Program
{
    static int _fail, _pass;
    static void Check(bool cond, string name) { if (cond) _pass++; else { _fail++; Console.WriteLine("FAIL: " + name); } }

    static int Main()
    {
        PowerGridTests();
        InventoryTests();
        CodeLockTests();
        ValveTests();
        PipeTests();
        FuseTests();
        SaveTests();
        Console.WriteLine($"{_pass} passed, {_fail} failed");
        return _fail == 0 ? 0 : 1;
    }

    static void PowerGridTests()
    {
        var g = new PowerGrid(3);
        g.AddZone(new PowerZone("light", "Đèn", PowerUse.Light));
        g.AddZone(new PowerZone("heat", "Sưởi", PowerUse.Heat));
        g.AddZone(new PowerZone("door", "Cửa", PowerUse.Door));
        g.AddZone(new PowerZone("comms", "Liên lạc", PowerUse.Comms, 2));
        Check(g.TurnOn("light") == PowerResult.Ok, "light on");
        Check(g.TurnOn("heat") == PowerResult.Ok, "heat on");
        Check(g.TurnOn("comms") == PowerResult.NotEnoughCapacity, "comms needs 2");
        Check(g.TurnOn("door") == PowerResult.Ok, "door on");
        Check(g.Free == 0, "full");
        g.TurnOff("heat"); g.TurnOff("door");
        Check(g.TurnOn("comms") == PowerResult.Ok, "comms fits after shedding");
        g.ArgusForce("light", false, true);
        Check(g.TurnOn("light") == PowerResult.LockedByArgus, "argus lock");
        g.ArgusRelease("light");
        Check(g.TurnOn("light") == PowerResult.Ok, "released");
        g.SetCapacity(2);
        Check(g.Used <= 2, "capacity shrink sheds load");
    }

    static void InventoryTests()
    {
        var inv = new Inventory();
        inv.Add(ItemDb.Ids.HeatGunEmpty); inv.Add(ItemDb.Ids.OilCan); inv.Add(ItemDb.Ids.Battery);
        Check(inv.TryCombine(ItemDb.Ids.OilCan, ItemDb.Ids.Battery) == null, "bad combine");
        Check(inv.TryCombine(ItemDb.Ids.Battery, ItemDb.Ids.HeatGunEmpty) == ItemDb.Ids.HeatGun, "combine either order");
        Check(inv.Has(ItemDb.Ids.HeatGun) && !inv.Has(ItemDb.Ids.Battery) && inv.Items.Count == 2, "combine result");
        inv.Select(ItemDb.Ids.HeatGun); Check(inv.Selected == ItemDb.Ids.HeatGun, "select");
        inv.Select(ItemDb.Ids.HeatGun); Check(inv.Selected == null, "toggle deselect");
        inv.Select(ItemDb.Ids.HeatGun); inv.Remove(ItemDb.Ids.HeatGun); Check(inv.Selected == null, "remove clears selection");
    }

    static void CodeLockTests()
    {
        var l = CodeLock.Digits("7309");
        foreach (var c in "7308") l.Press(c.ToString());
        Check(!l.Submit() && l.Entered.Count == 0, "wrong code clears");
        foreach (var c in "73091") l.Press(c.ToString());
        Check(l.Entered.Count == 4, "max length");
        Check(l.Submit() && l.Solved, "right code");
    }

    static void ValveTests()
    {
        var v = new ValvePuzzle();
        Check(!v.Solved, "starts unsolved");
        var sol = v.Solve();
        Check(sol != null, "solvable");
        for (int i = 0; i < 3; i++) for (int k = 0; k < sol[i]; k++) v.Turn(i);
        Check(v.Solved, "solution works");
        // Every start must be solvable (matrix invertible mod 5)
        bool all = true;
        for (int a = 0; a < 5; a++) for (int b = 0; b < 5; b++) for (int c = 0; c < 5; c++)
            if (new ValvePuzzle(a, b, c).Solve() == null) all = false;
        Check(all, "all starts solvable");
    }

    static void PipeTests()
    {
        Check(PipePuzzle.Rotate(Side.N | Side.E, 1) == (Side.E | Side.S), "rotate corner");
        Check(PipePuzzle.Rotate(Side.W, 1) == Side.N, "rotate wraps");
        var p = PipePuzzle.Chapter2FuelLine();
        Check(!p.Solved, "fuel starts unsolved");
        // Apply intended solution
        p.RotateTile(1, 0); p.RotateTile(1, 0);           // corner -> W|S
        p.RotateTile(1, 1);                               // straight -> vertical
        p.RotateTile(1, 2); p.RotateTile(1, 2);           // corner rot 2 -> 0 : N|E
        p.RotateTile(2, 2);                               // straight -> horizontal
        Check(p.Solved, "fuel solved by intended path");
        Check(!p.RotateTile(0, 0), "source fixed");
    }

    static void FuseTests()
    {
        var f = new FuseBox(new[] { 10, 20, 30 }, new int?[] { 20, 10, 0 });
        Check(!f.Solved, "fuses unsolved");
        f.Swap(0, 1);
        Check(f.Remove(2) == 0, "remove blown");
        Check(f.Insert(2, 30), "insert spare");
        Check(f.Solved, "fuses solved");
    }

    static void SaveTests()
    {
        var s = new GameState();
        var g = new PowerGrid(3); g.AddZone(new PowerZone("a", "A", PowerUse.Light)); g.TurnOn("a");
        s.Set(Flags.ToolboxOiled); s.Inventory.Add(ItemDb.Ids.Battery); s.AddDiaryPage(1); s.RevealHint("c1_door");
        var data = s.ToSave(g);
        var s2 = new GameState(); s2.Load(data);
        Check(s2.Has(Flags.ToolboxOiled) && s2.Inventory.Has(ItemDb.Ids.Battery), "load flags/items");
        Check(s2.DiaryPages.Contains(1) && s2.HintLevel("c1_door") == 1, "load pages/hints");
        Check(!s2.AddDiaryPage(13) && !s2.AddDiaryPage(1), "page bounds/dupes");
        Check(data.poweredZones.SequenceEqual(new[] { "a" }), "powered saved");
        for (int i = 1; i <= 12; i++) s2.AddDiaryPage(i);
        Check(s2.TrueEndingUnlocked, "true ending");
    }
}
