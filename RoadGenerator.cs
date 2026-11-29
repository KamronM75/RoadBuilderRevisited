using ColossalFramework;
using ColossalFramework.Packaging;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEngine;

namespace MyRoadBuilder
{
    public static partial class RoadGenerator
    {
        internal static Dictionary<string, NetInfo> activeCustomRoads = new Dictionary<string, NetInfo>();
        internal static Dictionary<string, RoadDesignConfig> savedRoadConfigs = new Dictionary<string, RoadDesignConfig>();

        public static string AddToLiveGame(RoadDesignConfig cfg)
        {
            if (cfg.Lanes == null || cfg.Lanes.Count == 0)
                return "Error: Add at least 1 road component first!";

            string key = (cfg.Name ?? "Custom Road").Trim();
            NetInfo road;

            if (!activeCustomRoads.TryGetValue(key, out road) || road == null)
            {
                road = CreateRoadPrefab(cfg);
                if (road == null) return "Error: Could not build road prefab.";

                activeCustomRoads[key] = road;
                road.gameObject.SetActive(false);
                PrefabCollection<NetInfo>.InitializePrefabs("MyRoadBuilder", new[] { road }, null);
            }

            savedRoadConfigs[key] = cfg.Clone();

            try
            {
                NetTool tool = ToolsModifierControl.SetTool<NetTool>();
                if (tool != null) tool.m_prefab = road;
            }
            catch { }

            return "Saved '" + key + "' to My Roads & equipped Road Tool! Click & drag to place.";
        }

        public static void DeleteSavedRoadEntry(string key)
        {
            if (string.IsNullOrEmpty(key)) return;
            // Remove from My Roads library list only (never destroys live Unity NetInfo objects, so zero crashes!)
            savedRoadConfigs.Remove(key);
        }

        public static string ExportFilesForSteam(RoadDesignConfig cfg, out string exportFolder, out string thumbPath)
        {
            string safeName = MakeSafeName(string.IsNullOrEmpty(cfg.Name) ? "Custom_Road" : cfg.Name);
            exportFolder = Path.Combine(ColossalFramework.IO.DataLocation.localApplicationData, "Addons\\Assets\\" + safeName + "_Workshop");
            Directory.CreateDirectory(exportFolder);

            thumbPath = Path.Combine(exportFolder, "PreviewImage.png");
            Texture2D thumb = BuildRoadTexture(cfg, 512, 512);
            File.WriteAllBytes(thumbPath, thumb.EncodeToPNG());
            UnityEngine.Object.Destroy(thumb);

            File.WriteAllText(Path.Combine(exportFolder, "Description.txt"), cfg.Name + "\r\nSpeed: " + cfg.SpeedKmh + " km/h\r\n\r\n" + cfg.Description);

            try
            {
                NetInfo road = CreateRoadPrefab(cfg);
                if (road != null)
                {
                    Package pkg = new Package(safeName);
                    pkg.AddAsset(safeName, road.gameObject, true);
                    pkg.Save(Path.Combine(exportFolder, safeName + ".crp"));
                    UnityEngine.Object.Destroy(road.gameObject);
                }
            }
            catch { }

            return safeName;
        }

        internal static void SetUICategory(PrefabInfo info, string cat)
        {
            try
            {
                FieldInfo f = typeof(PrefabInfo).GetField("m_UICategory", BindingFlags.NonPublic | BindingFlags.Instance);
                if (f != null) f.SetValue(info, cat);
            }
            catch { }
        }

        internal static string GetUICategory(PrefabInfo info)
        {
            try
            {
                FieldInfo f = typeof(PrefabInfo).GetField("m_UICategory", BindingFlags.NonPublic | BindingFlags.Instance);
                if (f != null) return f.GetValue(info) as string;
            }
            catch { }
            return "RoadsSmall";
        }

        private static string MakeSafeName(string name)
        {
            foreach (char c in Path.GetInvalidFileNameChars()) name = name.Replace(c, '_');
            return name;
        }
    }
}
