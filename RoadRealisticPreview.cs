using ColossalFramework.UI;
using UnityEngine;

namespace MyRoadBuilder
{
    public partial class RoadBuilderPanel
    {
        private void BuildPreviewAndBottomSection()
        {
            UIPanel prev = Card(14f, 232f, width - 28f, 380f, new Color32(34, 41, 51, 235), designerTabContent);
            Lbl(prev, "REALISTIC TOP-DOWN ROAD PREVIEW (Click Any Lane to Select & Edit)", 12f, 8f, 0.82f);

            selectedLaneLabel = Lbl(prev, "Selected: None", 12f, 32f, 0.85f);
            Btn(prev, "< Move", 265f, 28f, 85f, () => MoveSelected(-1));
            Btn(prev, "Move >", 356f, 28f, 85f, () => MoveSelected(1));
            Btn(prev, "Flip Dir", 447f, 28f, 85f, () => FlipSelected());
            Btn(prev, "-0.5m", 538f, 28f, 60f, () => ResizeSelected(-0.5f));
            Btn(prev, "+0.5m", 604f, 28f, 60f, () => ResizeSelected(0.5f));
            Btn(prev, "Del", 670f, 28f, 68f, () => DeleteSelected());

            roadCanvas = Card(12f, 64f, prev.width - 24f, 278f, new Color32(52, 84, 48, 255), prev);
            statsLabel = Lbl(prev, "", 12f, 350f, 0.85f);

            UIButton liveBtn = Btn(designerTabContent, "Add Road to Current City", 14f, 618f, 365f, () => ExecuteBuild(true));
            liveBtn.height = 38f;
            UIButton steamBtn = Btn(designerTabContent, "Publish to Steam Workshop", 390f, 618f, 376f, () => ExecuteBuild(false));
            steamBtn.height = 38f;
            statusLabel = Lbl(designerTabContent, "Ready - click Add Road to save it into My Roads & place it anytime.", 16f, 662f, 0.82f);
        }

        private void ExecuteBuild(bool live)
        {
            cfg.Name = nameField.text; cfg.Description = descField.text;
            float spd; float.TryParse(speedField.text, out spd);
            cfg.SpeedKmh = spd > 0f ? spd : 50f;
            if (live)
            {
                statusLabel.text = RoadGenerator.AddToLiveGame(cfg);
                UpdateSavedCountLabel();
            }
            else
            {
                WorkshopPublishModal.Open(cfg, statusLabel);
            }
        }

        private void AddSlot(CustomLaneType t, float w = -1f)
        {
            cfg.Lanes.Add(new LaneSlot(t, w > 0 ? w : RoadDesignConfig.DefaultWidth(t)));
            selectedIndex = cfg.Lanes.Count - 1; DrawRealisticRoad();
        }

        private void LoadPreset(int id)
        {
            cfg.Lanes.Clear();
            if (id == 1) { AddSlot(CustomLaneType.Sidewalk); AddSlot(CustomLaneType.CarB); AddSlot(CustomLaneType.CarA); AddSlot(CustomLaneType.Sidewalk); }
            else if (id == 2) { AddSlot(CustomLaneType.Sidewalk); AddSlot(CustomLaneType.CarB); AddSlot(CustomLaneType.CarB); AddSlot(CustomLaneType.TreeStrip); AddSlot(CustomLaneType.CarA); AddSlot(CustomLaneType.CarA); AddSlot(CustomLaneType.Sidewalk); }
            else if (id == 3) { AddSlot(CustomLaneType.Sidewalk); AddSlot(CustomLaneType.BikeB); AddSlot(CustomLaneType.BusB); AddSlot(CustomLaneType.CarB); AddSlot(CustomLaneType.CarA); AddSlot(CustomLaneType.BusA); AddSlot(CustomLaneType.BikeA); AddSlot(CustomLaneType.Sidewalk); }
            else { AddSlot(CustomLaneType.Shoulder); AddSlot(CustomLaneType.CarA); AddSlot(CustomLaneType.CarA); AddSlot(CustomLaneType.CarA); AddSlot(CustomLaneType.Shoulder); cfg.Style = RoadBaseStyle.Highway; styleLabel.text = "Style: Highway"; }
        }

        private void MoveSelected(int dir)
        {
            int target = selectedIndex + dir;
            if (selectedIndex < 0 || target < 0 || target >= cfg.Lanes.Count) return;
            var tmp = cfg.Lanes[selectedIndex]; cfg.Lanes[selectedIndex] = cfg.Lanes[target]; cfg.Lanes[target] = tmp;
            selectedIndex = target; DrawRealisticRoad();
        }

        private void ResizeSelected(float delta)
        {
            if (selectedIndex < 0 || selectedIndex >= cfg.Lanes.Count) return;
            cfg.Lanes[selectedIndex].Width = Mathf.Clamp(cfg.Lanes[selectedIndex].Width + delta, 1.0f, 6.0f);
            DrawRealisticRoad();
        }

        private void DeleteSelected()
        {
            if (selectedIndex < 0 || selectedIndex >= cfg.Lanes.Count) return;
            cfg.Lanes.RemoveAt(selectedIndex);
            selectedIndex = Mathf.Min(selectedIndex, cfg.Lanes.Count - 1);
            DrawRealisticRoad();
        }

        private void FlipSelected()
        {
            if (selectedIndex < 0 || selectedIndex >= cfg.Lanes.Count) return;
            CustomLaneType t = cfg.Lanes[selectedIndex].Type;
            if (t == CustomLaneType.CarA) t = CustomLaneType.CarB;
            else if (t == CustomLaneType.CarB) t = CustomLaneType.CarA;
            else if (t == CustomLaneType.BusA) t = CustomLaneType.BusB;
            else if (t == CustomLaneType.BusB) t = CustomLaneType.BusA;
            else if (t == CustomLaneType.BikeA) t = CustomLaneType.BikeB;
            else if (t == CustomLaneType.BikeB) t = CustomLaneType.BikeA;
            else if (t == CustomLaneType.TramA) t = CustomLaneType.TramB;
            else if (t == CustomLaneType.TramB) t = CustomLaneType.TramA;
            else if (t == CustomLaneType.MonorailA) t = CustomLaneType.MonorailB;
            else if (t == CustomLaneType.MonorailB) t = CustomLaneType.MonorailA;
            cfg.Lanes[selectedIndex].Type = t; DrawRealisticRoad();
        }
    }
}
