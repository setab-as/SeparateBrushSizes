using System;
using System.IO;
using SeparateBrushSizes;

// Stands in for the in-game panel: clamps like the real sliders do.
class FakeSliders : IBrushSliders
{
    float size = 14f, strength;
    public int Applied;
    public float AppliedSize;
    public float SizeMin { get { return 14f; } }
    public float SizeMax { get { return 2000f; } }
    public float Size { get { return size; } set { size = Math.Max(SizeMin, Math.Min(SizeMax, value)); } }
    public float Strength { get { return strength; } set { strength = Math.Max(0f, Math.Min(1f, value)); } }
    public void Apply() { Applied++; AppliedSize = size; }
}

// Two copies of the landscaping mod loaded together: the original, and one that was renamed.
namespace NaturalResourcesBrush.Detours { public class TerrainToolDetour { public static bool isDitch; } }
namespace Renamed.Detours { public class TerrainToolDetour { public static bool isDitch; } }
namespace Unrelated { public class TerrainToolDetour { public static int isDitch = 1; } }

static class Tests
{
    static int failed, passed;

    static void Near(string name, float expected, float actual)
    {
        if (Math.Abs(expected - actual) < 0.5f && Math.Abs(expected - actual) <= Math.Max(0.001f, expected * 0.002f)) passed++;
        else { failed++; Console.WriteLine("FAIL " + name + ": expected " + expected + ", got " + actual); }
    }
    static void True(string name, bool ok) { if (ok) passed++; else { failed++; Console.WriteLine("FAIL " + name); } }

    static void Main_Switching()
    {
        var s = new FakeSliders(); var m = new BrushMemory(); var w = new BrushSwitcher(m);
        s.Size = 900f; s.Strength = 0.3f;              // left over from something else
        w.Tick("Trees", s);
        Near("trees start on Single", 14f, s.Size);
        Near("trees start at full strength", 1f, s.Strength);
        True("tool is told the value", s.Applied == 1 && s.AppliedSize == 14f);

        s.Size = 200f; s.Strength = 0.7f; w.Tick("Trees", s);
        w.Tick("Shift", s);                            // sliders still hold the tree values here
        Near("terrain default strength", 0.5f, s.Strength);
        // slider position for a 100 brush, given the panel's squared scale
        Near("terrain default size", 14f + 1986f * (float)Math.Sqrt(86.0 / 1986.0), s.Size);

        s.Size = 1500f; s.Strength = 0.2f; w.Tick("Shift", s);
        w.Tick("Trees", s);
        Near("trees keep size", 200f, s.Size); Near("trees keep strength", 0.7f, s.Strength);
        w.Tick("Shift", s);
        Near("terrain keeps size", 1500f, s.Size); Near("terrain keeps strength", 0.2f, s.Strength);
    }

    static void PointerAndMissingPanel()
    {
        var s = new FakeSliders(); var m = new BrushMemory(); var w = new BrushSwitcher(m);
        w.Tick("Props", s); s.Size = 300f; w.Tick("Props", s);
        w.Tick(null, s); s.Size = 1000f; w.Tick(null, s);
        w.Tick("Props", s);
        Near("restored after the pointer", 300f, s.Size);
        w.Tick("Props", null); s.Size = 1000f; w.Tick("Props", s);
        Near("restored after the panel was gone", 300f, s.Size);
        int n = s.Applied; w.Tick("Props", s); w.Tick("Props", s);
        True("nothing re-applied while the tool is unchanged", s.Applied == n);
    }

    static void ResetWhileActive()
    {
        var s = new FakeSliders(); var m = new BrushMemory(); var w = new BrushSwitcher(m);
        w.Tick("Trees", s); s.Size = 700f; w.Tick("Trees", s);
        m.Clear(); w.Tick("Trees", s);
        Near("reset applies at once", 14f, s.Size);
        w.Tick("Shift", s); w.Tick("Trees", s);
        Near("reset sticks", 14f, s.Size);
    }

    static void Files()
    {
        string dir = Path.Combine(Path.GetTempPath(), "sbs-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        try
        {
            string f = Path.Combine(dir, "a.xml"); float a, b;
            True("missing file is fine", !BrushMemory.Load(f).TryGet("Trees", out a, out b));
            var m = new BrushMemory(); m.Set("Trees", 123.5f, 0.25f); m.Set("Sand", 14f, 1f);
            True("dirty after change", m.Dirty); m.Save(f); True("clean after save", !m.Dirty);
            m.Set("Sand", 14f, 1f); True("same value is not a change", !m.Dirty);
            var r = BrushMemory.Load(f);
            True("round trip", r.TryGet("Trees", out a, out b) && a == 123.5f && b == 0.25f);
            File.WriteAllText(f, "<not xml"); True("damaged file is fine", !BrushMemory.Load(f).TryGet("Trees", out a, out b));

            m.Set("Trees", float.NaN, 0.5f); m.Set("Shift", 99999f, -4f); m.Save(f);
            var s = new FakeSliders(); var w = new BrushSwitcher(BrushMemory.Load(f));
            w.Tick("Trees", s); Near("NaN falls back to default", 14f, s.Size);
            w.Tick("Shift", s); Near("too big is limited", 2000f, s.Size); Near("negative strength is limited", 0f, s.Strength);
        }
        finally { Directory.Delete(dir, true); }
    }

    static void Ditch()
    {
        var mine = new System.Reflection.Assembly[] { typeof(Tests).Assembly };
        True("no landscaping mod means no ditch", !new DitchFlag(new System.Reflection.Assembly[] { typeof(string).Assembly }).IsSet);
        var d = new DitchFlag(mine);
        True("off at first", !d.IsSet);
        NaturalResourcesBrush.Detours.TerrainToolDetour.isDitch = true;
        True("original mod", d.IsSet);
        NaturalResourcesBrush.Detours.TerrainToolDetour.isDitch = false;
        Renamed.Detours.TerrainToolDetour.isDitch = true;
        True("renamed mod, with the original also loaded", d.IsSet);
        Renamed.Detours.TerrainToolDetour.isDitch = false;
        True("off again", !d.IsSet);
    }

    static int Main()
    {
        Ditch();
        Main_Switching(); PointerAndMissingPanel(); ResetWhileActive(); Files();
        Console.WriteLine(passed + " passed, " + failed + " failed");
        return failed == 0 ? 0 : 1;
    }
}
