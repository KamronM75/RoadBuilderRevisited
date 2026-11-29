using ColossalFramework;
using ColossalFramework.Globalization;
using ColossalFramework.UI;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace MyRoadBuilder
{
    public static partial class RoadGenerator
    {
        public static NetInfo CreateRoadPrefab(RoadDesignConfig cfg, string internalPrefabName = null)
        {
            if (string.IsNullOrEmpty(cfg.Name)) cfg.Name = "Custom Road";
            if (cfg.Lanes == null || cfg.Lanes.Count == 0) return null;

            string tpl = PickBestTemplate(cfg);
            NetInfo template = PrefabCollection<NetInfo>.FindLoaded(tpl) ?? PrefabCollection<NetInfo>.FindLoaded("Basic Road");
            if (template == null) return null;

            string objName = string.IsNullOrEmpty(internalPrefabName) ? cfg.Name : internalPrefabName;

            GameObject cloneObj = UnityEngine.Object.Instantiate(template.gameObject);
            cloneObj.name = objName;
            NetInfo road = cloneObj.GetComponent<NetInfo>();

            road.m_prefabInitialized = false;
            SetUICategory(road, GetUICategory(template));
            road.m_UIPriority = 100;
            road.m_availableIn = ItemClass.Availability.All;
            road.m_placementStyle = ItemClass.Placement.Manual;

            road.m_followTerrain = true;
            road.m_flattenTerrain = true;
            road.m_createPavement = cfg.Style != RoadBaseStyle.Highway;
            road.m_createGravel = cfg.Style == RoadBaseStyle.Rural;
            road.m_createRuining = true;
            road.m_surfaceLevel = 0f;
            road.m_buildHeight = 0f;
            road.m_lowerTerrain = false;
            road.m_clipTerrain = false;

            RoadAI tplAI = template.GetComponent<RoadAI>();
            RoadAI ai = cloneObj.GetComponent<RoadAI>();
            if (ai != null)
            {
                road.m_netAI = ai;
                ai.m_info = road;
                if (tplAI != null)
                {
                    ai.m_elevatedInfo = tplAI.m_elevatedInfo;
                    ai.m_bridgeInfo = tplAI.m_bridgeInfo;
                    ai.m_slopeInfo = tplAI.m_slopeInfo;
                    ai.m_tunnelInfo = tplAI.m_tunnelInfo;
                }
            }

            RegisterLocaleName(objName, cfg.Name, cfg.Description);
            if (objName != cfg.Name) RegisterLocaleName(cfg.Name, cfg.Name, cfg.Description);

            float totalW = 0f;
            foreach (var l in cfg.Lanes) totalW += l.Width;
            float scaleRatio = totalW / Mathf.Max(1f, template.m_halfWidth * 2f);
            road.m_halfWidth = totalW / 2f;
            road.m_pavementWidth = Mathf.Clamp(template.m_pavementWidth * scaleRatio, 1.5f, 6f);
            road.m_canCrossLanes = cfg.Style != RoadBaseStyle.Highway;

            ScaleRoadMeshes(road, scaleRatio);

            Texture2D iconTex = BuildRoadTexture(cfg, 109, 100);
            UITextureAtlas atlas = CreateAtlas(objName + "_Atlas", iconTex);
            if (atlas != null) { road.m_Atlas = atlas; road.m_Thumbnail = "Thumb"; }

            float curX = -road.m_halfWidth;
            float spd = cfg.SpeedKmh / 50f;
            List<NetInfo.Lane> built = new List<NetInfo.Lane>();

            foreach (var slot in cfg.Lanes)
            {
                float cx = curX + (slot.Width / 2f);
                curX += slot.Width;
                if (slot.Type == CustomLaneType.GrassMedian || slot.Type == CustomLaneType.ConcreteMedian || slot.Type == CustomLaneType.TreeStrip) continue;

                NetInfo.Lane nl = new NetInfo.Lane();
                nl.m_position = cx;
                nl.m_width = slot.Width;
                nl.m_speedLimit = spd;
                nl.m_verticalOffset = (slot.Type == CustomLaneType.Sidewalk) ? 0.3f : 0f;
                ApplyRules(nl, slot.Type);
                built.Add(nl);
            }

            road.m_lanes = built.ToArray();
            return road;
        }

        private static void RegisterLocaleName(string key, string displayTitle, string desc)
        {
            try
            {
                FieldInfo field = typeof(LocaleManager).GetField("m_Locale", BindingFlags.NonPublic | BindingFlags.Instance);
                if (field != null)
                {
                    Locale locale = field.GetValue(SingletonLite<LocaleManager>.instance) as Locale;
                    if (locale != null)
                    {
                        locale.AddLocalizedString(new Locale.Key { m_Identifier = "NET_TITLE", m_Key = key }, displayTitle);
                        locale.AddLocalizedString(new Locale.Key { m_Identifier = "NET_DESC", m_Key = key }, desc ?? displayTitle);
                    }
                }
            }
            catch { }
        }

        private static string PickBestTemplate(RoadDesignConfig cfg)
        {
            if (cfg.Style == RoadBaseStyle.Highway) return "Highway";
            int v = 0;
            foreach (var l in cfg.Lanes)
                if (l.Type.ToString().StartsWith("Car") || l.Type.ToString().StartsWith("Bus") || l.Type.ToString().StartsWith("Tram")) v++;
            if (v >= 5) return "Large Road";
            if (v >= 3) return "Medium Road";
            return "Basic Road";
        }

        private static void ScaleRoadMeshes(NetInfo road, float scaleX)
        {
            if (road.m_segments != null)
                foreach (var seg in road.m_segments) { if (seg.m_mesh != null) seg.m_mesh = ScaleX(seg.m_mesh, scaleX); if (seg.m_lodMesh != null) seg.m_lodMesh = ScaleX(seg.m_lodMesh, scaleX); }
            if (road.m_nodes != null)
                foreach (var node in road.m_nodes) { if (node.m_mesh != null) node.m_mesh = ScaleX(node.m_mesh, scaleX); if (node.m_lodMesh != null) node.m_lodMesh = ScaleX(node.m_lodMesh, scaleX); }
        }

        private static Mesh ScaleX(Mesh src, float scaleX)
        {
            Mesh m = UnityEngine.Object.Instantiate(src);
            Vector3[] verts = m.vertices;
            for (int i = 0; i < verts.Length; i++) verts[i].x *= scaleX;
            m.vertices = verts; m.RecalculateBounds();
            return m;
        }
    }
}
