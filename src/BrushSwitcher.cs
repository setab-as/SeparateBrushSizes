using System;

namespace SeparateBrushSizes
{
    /// <summary>The size and strength sliders of the Brush Options panel.</summary>
    public interface IBrushSliders
    {
        float SizeMin { get; }
        float SizeMax { get; }
        float Size { get; set; }
        float Strength { get; set; }
        /// <summary>Pass the slider values on to the active tool.</summary>
        void Apply();
    }

    /// <summary>Restores a tool's values when it is picked, and records changes while it is in use.</summary>
    public class BrushSwitcher
    {
        private const float DefaultTerrainSize = 100f;
        private const float DefaultTerrainStrength = 0.5f;

        private readonly BrushMemory memory;
        private string lastTool;

        public BrushSwitcher(BrushMemory memory)
        {
            this.memory = memory;
        }

        /// <summary>Call every frame. Returns true when the active tool changed.</summary>
        /// <param name="tool">Name of the active brush tool, or null for any other tool.</param>
        /// <param name="sliders">The panel, or null if it does not exist right now.</param>
        public bool Tick(string tool, IBrushSliders sliders)
        {
            if (sliders == null) tool = null;
            bool changed = tool != lastTool;
            lastTool = tool;
            if (tool == null) return changed;

            float size, strength;
            bool known = memory.TryGet(tool, out size, out strength);

            // Not known although the tool did not change: the player pressed reset.
            if (changed || !known)
            {
                if (!known || !IsNumber(size)) size = DefaultSize(tool, sliders);
                if (!known || !IsNumber(strength)) strength = IsPlacement(tool) ? 1f : DefaultTerrainStrength;
                sliders.Size = size;
                sliders.Strength = strength;
                sliders.Apply();
            }

            // Read back, because the sliders round and limit what they are given.
            memory.Set(tool, sliders.Size, sliders.Strength);
            return changed;
        }

        private static bool IsPlacement(string tool)
        {
            return tool == "Trees" || tool == "Props";
        }

        private static float DefaultSize(string tool, IBrushSliders sliders)
        {
            if (IsPlacement(tool)) return sliders.SizeMin; // the panel shows this as "Single"
            // The panel squares the slider position, so undo that to land on the wanted size.
            float range = sliders.SizeMax - sliders.SizeMin;
            if (range <= 0f) return sliders.SizeMin;
            float part = Math.Max(0f, Math.Min(1f, (DefaultTerrainSize - sliders.SizeMin) / range));
            return sliders.SizeMin + range * (float)Math.Sqrt(part);
        }

        private static bool IsNumber(float value)
        {
            return !float.IsNaN(value) && !float.IsInfinity(value);
        }
    }
}
