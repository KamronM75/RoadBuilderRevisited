using ColossalFramework.UI;
using System.Collections.Generic;
using UnityEngine;

namespace MyRoadBuilder
{
    public partial class RoadBuilderPanel
    {
        private UIScrollablePanel myRoadsListPanel;
        private UILabel myRoadsStatusLabel, detailsTitleLabel, detailsStatsLabel, detailsDescLabel, detailsLanesLabel;
        private string inspectedRoadKey = null;

        private void BuildMyRoadsLibrarySection()
        {
            UIPanel headerCard = Card(14f, 0f, width - 28f, 40f, new Color32(34, 41, 51, 235), myRoadsTabContent);
            Lbl(headerCard, "MY SAVED ROADS (Click Any Road Row to Inspect Characteristics Below)", 12f, 11f, 0.85f);

            myRoadsListPanel = myRoadsTabContent.AddUIComponent<UIScrollablePanel>();
            myRoadsListPanel.width = width - 28f;
            myRoadsListPanel.height = 370f;
            myRoadsListPanel.relativePosition = new Vector3(14f, 46f);
            myRoadsListPanel.autoLayout = true;
            myRoadsListPanel.autoLayoutDirection = LayoutDirection.Vertical;
            myRoadsListPanel.autoLayoutPadding = new RectOffset(0, 0, 0, 8);
            myRoadsListPanel.clipChildren = true;

            UIPanel detailsBox = Card(14f, 424f, width - 28f, 224f, new Color32(30, 37, 47, 245), myRoadsTabContent);
            detailsTitleLabel = Lbl(detailsBox, "ROAD CHARACTERISTICS: Click any road above to inspect its full details", 14f, 10f, 0.92f);
            detailsStatsLabel = Lbl(detailsBox, "Style: -   |   Speed Limit: -   |   Total Width: -   |   Components: -", 14f, 38f, 0.84f);
            detailsDescLabel = Lbl(detailsBox, "Description: -", 14f, 64f, 0.82f);

            detailsLanesLabel = Lbl(detailsBox, "Lane Breakdown: Select a road above to view every lane and width.", 14f, 92f, 0.80f);
            detailsLanesLabel.wordWrap = true;
            detailsLanesLabel.autoSize = false;
            detailsLanesLabel.width = detailsBox.width - 28f;
            detailsLanesLabel.height = 120f;

            myRoadsStatusLabel = Lbl(myRoadsTabContent, "Click any saved road to inspect it, or click 'Use This Road' / 'Delete This Road'.", 16f, 656f, 0.82f);
        }

        private void RefreshMyRoadsLibrary()
        {
            if (myRoadsListPanel == null) return;
            for (int i = myRoadsListPanel.components.Count - 1; i >= 0; i--)
                UnityEngine.Object.Destroy(myRoadsListPanel.components[i].gameObject);

            if (RoadGenerator.savedRoadConfigs.Count == 0)
            {
                UIPanel emptyCard = Card(0f, 0f, myRoadsListPanel.width, 64f, new Color32(34, 41, 51, 235), myRoadsListPanel);
                Lbl(emptyCard, "No roads saved yet! Design a road in 'Road Designer' and click 'Add Road to Current City'.", 16f, 22f, 0.86f);
                ShowRoadCharacteristics(null);
                return;
            }

            foreach (KeyValuePair<string, RoadDesignConfig> kvp in RoadGenerator.savedRoadConfigs)
            {
                string rName = kvp.Key;
                RoadDesignConfig savedCfg = kvp.Value;
                NetInfo prefab;
                RoadGenerator.activeCustomRoads.TryGetValue(rName, out prefab);

                float totalW = 0f;
                foreach (var l in savedCfg.Lanes) totalW += l.Width;

                Color32 rowColor = (inspectedRoadKey == rName) ? new Color32(46, 62, 84, 245) : new Color32(34, 41, 51, 240);
                UIPanel row = Card(0f, 0f, myRoadsListPanel.width, 60f, rowColor, myRoadsListPanel);
                row.isInteractive = true;

                row.eventClick += (c, e) =>
                {
                    inspectedRoadKey = rName;
                    ShowRoadCharacteristics(savedCfg);
                    RefreshMyRoadsLibrary();
                    myRoadsStatusLabel.text = "Inspecting '" + rName + "' characteristics below.";
                };

                UILabel titleLbl = Lbl(row, rName, 14f, 9f, 0.98f);
                UILabel subLbl = Lbl(row, savedCfg.Lanes.Count + " lanes/medians  |  " + totalW.ToString("0.0") + "m wide  |  " + savedCfg.SpeedKmh + " km/h", 14f, 34f, 0.80f);
                titleLbl.isInteractive = false;
                subLbl.isInteractive = false;

                UIButton useBtn = Btn(row, "Use This Road", row.width - 296f, 14f, 140f, () =>
                {
                    if (prefab != null)
                    {
                        NetTool tool = ToolsModifierControl.SetTool<NetTool>();
                        if (tool != null) tool.m_prefab = prefab;
                        myRoadsStatusLabel.text = "Equipped '" + rName + "'! Click and drag on the map to build.";
                    }
                });
                useBtn.height = 32f;

                UIButton delBtn = Btn(row, "Delete This Road", row.width - 148f, 14f, 136f, () =>
                {
                    RoadGenerator.DeleteSavedRoadEntry(rName);
                    if (inspectedRoadKey == rName) inspectedRoadKey = null;
                    UpdateSavedCountLabel();
                    RefreshMyRoadsLibrary();
                    myRoadsStatusLabel.text = "Deleted '" + rName + "' from My Roads.";
                });
                delBtn.height = 32f;
            }

            if (!string.IsNullOrEmpty(inspectedRoadKey) && RoadGenerator.savedRoadConfigs.ContainsKey(inspectedRoadKey))
                ShowRoadCharacteristics(RoadGenerator.savedRoadConfigs[inspectedRoadKey]);
            else
                ShowRoadCharacteristics(null);
        }

        private void ShowRoadCharacteristics(RoadDesignConfig c)
        {
            if (detailsTitleLabel == null) return;
            if (c == null)
            {
                detailsTitleLabel.text = "ROAD CHARACTERISTICS: Click any road above to inspect its full details";
                detailsStatsLabel.text = "Style: -   |   Speed Limit: -   |   Total Width: -   |   Components: -";
                detailsDescLabel.text = "Description: -";
                detailsLanesLabel.text = "Lane Breakdown: Select a road above to view every lane and width.";
                return;
            }

            float totalW = 0f;
            List<string> laneItems = new List<string>();
            for (int i = 0; i < c.Lanes.Count; i++)
            {
                LaneSlot s = c.Lanes[i];
                totalW += s.Width;
                laneItems.Add((i + 1) + ". " + s.Type + " (" + s.Width.ToString("0.0") + "m)");
            }

            string styleName = c.Style == RoadBaseStyle.Highway ? "Highway" : c.Style == RoadBaseStyle.Rural ? "Rural" : "City Street";
            detailsTitleLabel.text = "ROAD CHARACTERISTICS: " + c.Name;
            detailsStatsLabel.text = "Style: " + styleName + "   |   Speed Limit: " + c.SpeedKmh + " km/h   |   Total Width: " + totalW.ToString("0.0") + "m   |   Components: " + c.Lanes.Count;
            detailsDescLabel.text = "Description: " + (string.IsNullOrEmpty(c.Description) ? "None" : c.Description);
            detailsLanesLabel.text = "Lane Breakdown (Left to Right): " + string.Join("  ->  ", laneItems.ToArray());
        }
    }
}
