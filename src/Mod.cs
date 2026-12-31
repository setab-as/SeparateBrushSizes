using System;
using System.IO;
using System.Reflection;
using ColossalFramework.IO;
using ICities;
using UnityEngine;

[assembly: AssemblyTitle("Separate Brush Sizes")]
[assembly: AssemblyVersion("1.0.0.0")]

namespace SeparateBrushSizes
{
    public class Mod : IUserMod
    {
        private static BrushMemory memory;

        public string Name { get { return "Separate Brush Sizes"; } }

        public string Description
        {
            get { return "Trees, props and each landscaping tool remember their own brush size and strength."; }
        }

        internal static BrushMemory Memory
        {
            get { return memory ?? (memory = BrushMemory.Load(SettingsPath)); }
        }

        private static string SettingsPath
        {
            get { return Path.Combine(DataLocation.localApplicationData, "SeparateBrushSizes.xml"); }
        }

        public void OnSettingsUI(UIHelperBase helper)
        {
            helper.AddGroup("Separate Brush Sizes").AddButton("Reset all brush sizes", OnReset);
        }

        private static void OnReset()
        {
            Memory.Clear();
            SaveIfChanged();
        }

        internal static void SaveIfChanged()
        {
            if (!Memory.Dirty) return;
            try
            {
                Memory.Save(SettingsPath);
            }
            catch (Exception e)
            {
                Debug.LogWarning("[Separate Brush Sizes] Could not save the brush sizes: " + e.Message);
            }
        }
    }

    public class Loading : LoadingExtensionBase
    {
        private static GameObject watcher;

        public override void OnCreated(ILoading loading)
        {
            base.OnCreated(loading);
            // Only when the mod is switched on while a city is already open.
            if (loading.loadingComplete && loading.currentMode == AppMode.Game) StartWatching();
        }

        public override void OnLevelLoaded(LoadMode mode)
        {
            if (mode == LoadMode.NewGame || mode == LoadMode.LoadGame || mode == LoadMode.NewGameFromScenario)
                StartWatching();
        }

        public override void OnLevelUnloading()
        {
            StopWatching();
        }

        public override void OnReleased()
        {
            StopWatching();
            base.OnReleased();
        }

        private static void StartWatching()
        {
            StopWatching();
            watcher = new GameObject("SeparateBrushSizes");
            watcher.AddComponent<BrushWatcher>();
        }

        private static void StopWatching()
        {
            if (watcher != null) UnityEngine.Object.Destroy(watcher);
            watcher = null;
        }
    }
}
