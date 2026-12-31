using System;
using UnityEngine;

namespace SeparateBrushSizes
{
    /// <summary>Runs while a city is open and tells the switcher which tool is active.</summary>
    public class BrushWatcher : MonoBehaviour
    {
        private const float PanelSearchInterval = 1f;

        private BrushSwitcher switcher;
        private GameBrushSliders sliders;
        private DitchFlag ditch;
        private float nextPanelSearch;

        private void Awake()
        {
            switcher = new BrushSwitcher(Mod.Memory);
            ditch = new DitchFlag(AppDomain.CurrentDomain.GetAssemblies());
        }

        // Late, so that a click on a tool button has been fully handled by then.
        private void LateUpdate()
        {
            try
            {
                string tool = ActiveTool();
                if (switcher.Tick(tool, tool == null ? null : FindSliders())) Mod.SaveIfChanged();
            }
            catch (Exception e)
            {
                Debug.LogError("[Separate Brush Sizes] Stopped because of an error: " + e);
                enabled = false;
            }
        }

        private void OnDestroy()
        {
            Mod.SaveIfChanged();
        }

        private string ActiveTool()
        {
            ToolController controller = ToolsModifierControl.toolController;
            if (controller == null) return null;
            ToolBase current = controller.CurrentTool;

            if (current is TreeTool) return "Trees";
            if (current is PropTool) return "Props";

            TerrainTool terrain = current as TerrainTool;
            if (terrain != null)
            {
                // Ditch is the Shift tool with a flag set by Extra Landscaping Tools.
                if (ditch.IsSet) return "Ditch";
                return terrain.m_mode.ToString();
            }

            ResourceTool resource = current as ResourceTool;
            return resource != null ? resource.m_resource.ToString() : null;
        }

        private GameBrushSliders FindSliders()
        {
            if (sliders != null && sliders.IsReady) return sliders;
            sliders = null;
            if (Time.realtimeSinceStartup < nextPanelSearch) return null;
            nextPanelSearch = Time.realtimeSinceStartup + PanelSearchInterval;

            BrushOptionPanel panel = FindObjectOfType<BrushOptionPanel>();
            if (panel == null) return null;
            GameBrushSliders found = new GameBrushSliders(panel);
            if (found.IsReady) sliders = found;
            return sliders;
        }
    }
}
