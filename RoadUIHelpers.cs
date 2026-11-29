using ColossalFramework.UI;
using UnityEngine;

namespace MyRoadBuilder
{
    public partial class RoadBuilderPanel
    {
        private void DrawRealisticRoad()
        {
            foreach (Transform c in roadCanvas.transform) Destroy(c.gameObject);
            if (cfg.Lanes.Count == 0) { statsLabel.text = "Total Width: 0m  |  Elements: 0"; selectedLaneLabel.text = "Selected: None"; return; }

            float totalW = 0f;
            foreach (var l in cfg.Lanes) totalW += l.Width;
            float scale = Mathf.Min(34f, (roadCanvas.width - 60f) / totalW);
            float roadPxW = totalW * scale;
            float curX = (roadCanvas.width - roadPxW) / 2f;

            for (int gx = 0; gx < roadCanvas.width; gx += 40) Card(gx, 0f, 20f, roadCanvas.height, new Color32(47, 77, 43, 255), roadCanvas);
            Card(curX - 8f, 0f, roadPxW + 16f, roadCanvas.height, new Color32(22, 24, 27, 255), roadCanvas);

            for (int i = 0; i < cfg.Lanes.Count; i++)
            {
                int idx = i; LaneSlot slot = cfg.Lanes[i];
                float w = slot.Width * scale;
                UIPanel strip = Card(curX, 0f, Mathf.Max(14f, w), roadCanvas.height, GetAsphaltColor(slot.Type, idx == selectedIndex), roadCanvas);

                if (slot.Type == CustomLaneType.Sidewalk || slot.Type == CustomLaneType.PedestrianMall)
                {
                    for (int sy = 0; sy < strip.height; sy += 28) Card(0f, sy, strip.width, 1f, new Color32(140, 143, 148, 140), strip);
                    Card(0f, 0f, 2f, strip.height, new Color32(215, 218, 222, 200), strip);
                    Card(strip.width - 2f, 0f, 2f, strip.height, new Color32(110, 113, 118, 220), strip);
                }
                else if (slot.Type.ToString().StartsWith("Tram") || slot.Type.ToString().StartsWith("Monorail"))
                {
                    for (int ry = 6; ry < strip.height; ry += 16) Card(4f, ry, strip.width - 8f, 3f, new Color32(42, 44, 48, 200), strip);
                    Card(strip.width * 0.28f, 0f, 2f, strip.height, new Color32(205, 210, 220, 240), strip);
                    Card(strip.width * 0.72f, 0f, 2f, strip.height, new Color32(205, 210, 220, 240), strip);
                }
                else if (i < cfg.Lanes.Count - 1 && !IsBarrier(slot.Type) && !IsBarrier(cfg.Lanes[i + 1].Type))
                {
                    if (slot.Type.ToString().EndsWith("A") != cfg.Lanes[i + 1].Type.ToString().EndsWith("A"))
                    {
                        Card(strip.width - 5f, 0f, 2f, strip.height, new Color32(240, 192, 42, 240), strip);
                        Card(strip.width - 2f, 0f, 2f, strip.height, new Color32(240, 192, 42, 240), strip);
                    }
                    else for (int y = 12; y < strip.height; y += 36) Card(strip.width - 2f, y, 2f, 18f, new Color32(240, 240, 240, 200), strip);
                }

                if (slot.Type == CustomLaneType.GrassMedian || slot.Type == CustomLaneType.TreeStrip)
                {
                    for (int ty = 22; ty < strip.height - 22; ty += 68)
                    {
                        Card((strip.width / 2f) - 10f, ty, 20f, 20f, new Color32(28, 78, 32, 255), strip);
                        Card((strip.width / 2f) - 7f, ty + 3f, 14f, 14f, new Color32(48, 128, 52, 255), strip);
                    }
                }

                string s = slot.Type.ToString();
                string arrow = s.EndsWith("A") ? "^" : (s.EndsWith("B") ? "v" : (slot.Type == CustomLaneType.Parking ? "P" : ""));
                if (arrow != "") Lbl(strip, arrow, (strip.width / 2f) - 5f, 110f, 1.35f).textColor = new Color32(240, 240, 240, 210);
                if (s.StartsWith("Bus")) Lbl(strip, "BUS", (strip.width / 2f) - 12f, 155f, 0.72f);
                if (s.StartsWith("Bike")) Lbl(strip, "BIKE", (strip.width / 2f) - 13f, 155f, 0.68f);
                Lbl(strip, slot.Width.ToString("0.0") + "m", (strip.width / 2f) - 12f, 250f, 0.65f);

                strip.eventMouseDown += (c, p) => { selectedIndex = idx; DrawRealisticRoad(); };
                curX += w;
            }

            if (selectedIndex >= 0 && selectedIndex < cfg.Lanes.Count)
                selectedLaneLabel.text = "Selected #" + (selectedIndex + 1) + ": " + CleanName(cfg.Lanes[selectedIndex].Type) + " (" + cfg.Lanes[selectedIndex].Width.ToString("0.0") + "m)";
            statsLabel.text = "Total Width: " + totalW.ToString("0.0") + "m  |  Elements: " + cfg.Lanes.Count;
        }
    }
}
