using ColossalFramework.UI;
using UnityEngine;

namespace MyRoadBuilder
{
    public static partial class RoadGenerator
    {
        private static Texture2D BuildRoadTexture(RoadDesignConfig cfg, int w, int h)
        {
            Texture2D tex = new Texture2D(w, h, TextureFormat.ARGB32, false);
            Color[] bg = new Color[w * h];
            for (int i = 0; i < bg.Length; i++) bg[i] = new Color(0.20f, 0.31f, 0.21f, 1f);
            tex.SetPixels(bg);

            float totalW = 0f;
            foreach (var l in cfg.Lanes) totalW += l.Width;
            float scale = (w * 0.84f) / Mathf.Max(1f, totalW);
            int curX = Mathf.RoundToInt((w - (totalW * scale)) / 2f);

            foreach (var l in cfg.Lanes)
            {
                int lw = Mathf.Max(2, Mathf.RoundToInt(l.Width * scale));
                Color c = new Color(0.18f, 0.19f, 0.21f, 1f);
                if (l.Type == CustomLaneType.Sidewalk) c = new Color(0.72f, 0.74f, 0.76f, 1f);
                else if (l.Type == CustomLaneType.GrassMedian || l.Type == CustomLaneType.TreeStrip) c = new Color(0.23f, 0.54f, 0.25f, 1f);
                else if (l.Type.ToString().StartsWith("Bus")) c = new Color(0.62f, 0.20f, 0.20f, 1f);
                else if (l.Type.ToString().StartsWith("Bike")) c = new Color(0.18f, 0.55f, 0.38f, 1f);

                for (int x = curX; x < Mathf.Min(w, curX + lw - 1); x++)
                    for (int y = 0; y < h; y++) tex.SetPixel(x, y, c);
                curX += lw;
            }
            tex.Apply();
            return tex;
        }

        private static UITextureAtlas CreateAtlas(string name, Texture2D tex)
        {
            Shader sh = Shader.Find("UI/Default UI Shader") ?? Shader.Find("Unlit/Texture") ?? Shader.Find("Diffuse");
            if (sh == null) return null;
            UITextureAtlas atlas = ScriptableObject.CreateInstance<UITextureAtlas>();
            atlas.name = name;
            atlas.material = new Material(sh) { mainTexture = tex };

            string[] states = new string[] { "Thumb", "ThumbFocused", "ThumbHovered", "ThumbPressed", "ThumbDisabled" };
            foreach (string s in states)
            {
                atlas.AddSprite(new UITextureAtlas.SpriteInfo { name = s, texture = tex, region = new Rect(0f, 0f, 1f, 1f) });
            }
            return atlas;
        }

        private static void ApplyRules(NetInfo.Lane lane, CustomLaneType t)
        {
            if (t == CustomLaneType.Sidewalk || t == CustomLaneType.PedestrianMall) { lane.m_laneType = NetInfo.LaneType.Pedestrian; lane.m_vehicleType = VehicleInfo.VehicleType.None; lane.m_direction = NetInfo.Direction.Both; }
            else if (t == CustomLaneType.CarA) { lane.m_laneType = NetInfo.LaneType.Vehicle; lane.m_vehicleType = VehicleInfo.VehicleType.Car; lane.m_direction = NetInfo.Direction.Forward; }
            else if (t == CustomLaneType.CarB) { lane.m_laneType = NetInfo.LaneType.Vehicle; lane.m_vehicleType = VehicleInfo.VehicleType.Car; lane.m_direction = NetInfo.Direction.Backward; }
            else if (t == CustomLaneType.BusA) { lane.m_laneType = NetInfo.LaneType.TransportVehicle; lane.m_vehicleType = VehicleInfo.VehicleType.Car; lane.m_direction = NetInfo.Direction.Forward; }
            else if (t == CustomLaneType.BusB) { lane.m_laneType = NetInfo.LaneType.TransportVehicle; lane.m_vehicleType = VehicleInfo.VehicleType.Car; lane.m_direction = NetInfo.Direction.Backward; }
            else if (t == CustomLaneType.BikeA) { lane.m_laneType = NetInfo.LaneType.Vehicle; lane.m_vehicleType = VehicleInfo.VehicleType.Bicycle; lane.m_direction = NetInfo.Direction.Forward; }
            else if (t == CustomLaneType.BikeB) { lane.m_laneType = NetInfo.LaneType.Vehicle; lane.m_vehicleType = VehicleInfo.VehicleType.Bicycle; lane.m_direction = NetInfo.Direction.Backward; }
            else if (t == CustomLaneType.TramA) { lane.m_laneType = NetInfo.LaneType.Vehicle; lane.m_vehicleType = VehicleInfo.VehicleType.Tram; lane.m_direction = NetInfo.Direction.Forward; }
            else if (t == CustomLaneType.TramB) { lane.m_laneType = NetInfo.LaneType.Vehicle; lane.m_vehicleType = VehicleInfo.VehicleType.Tram; lane.m_direction = NetInfo.Direction.Backward; }
            else if (t == CustomLaneType.MonorailA) { lane.m_laneType = NetInfo.LaneType.Vehicle; lane.m_vehicleType = VehicleInfo.VehicleType.Monorail; lane.m_direction = NetInfo.Direction.Forward; }
            else if (t == CustomLaneType.MonorailB) { lane.m_laneType = NetInfo.LaneType.Vehicle; lane.m_vehicleType = VehicleInfo.VehicleType.Monorail; lane.m_direction = NetInfo.Direction.Backward; }
            else { lane.m_laneType = NetInfo.LaneType.Parking; lane.m_vehicleType = VehicleInfo.VehicleType.Car; lane.m_direction = NetInfo.Direction.Both; }
        }
    }
}
