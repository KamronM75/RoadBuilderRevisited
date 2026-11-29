using ColossalFramework.UI;
using UnityEngine;

namespace MyRoadBuilder
{
    public partial class RoadBuilderPanel : UIPanel
    {
        private RoadDesignConfig cfg = new RoadDesignConfig();
        private UITextField nameField, speedField, descField;
        private UILabel styleLabel, statsLabel, statusLabel, selectedLaneLabel;
        private UIPanel roadCanvas, designerTabContent, myRoadsTabContent;
        private UIButton tabDesignerBtn, tabMyRoadsBtn;
        private int selectedIndex = -1;

        public override void Start()
        {
            base.Start();
            backgroundSprite = "MenuPanel2"; color = new Color32(24, 29, 36, 248);
            width = 780f; height = 770f; canFocus = true; isInteractive = true;
            relativePosition = new Vector3(110f, 55f);

            UIDragHandle drag = AddUIComponent<UIDragHandle>();
            drag.target = this; drag.width = width - 45f; drag.height = 42f; drag.relativePosition = Vector3.zero;

            Lbl(this, "ROAD BUILDER STUDIO", 16f, 11f, 1.15f);
            Btn(this, "X", width - 40f, 8f, 30f, () => Hide());

            tabDesignerBtn = Btn(this, "Road Designer", 14f, 46f, 180f, () => SwitchTab(true));
            tabDesignerBtn.height = 30f;
            tabMyRoadsBtn = Btn(this, "My Roads (0)", 202f, 46f, 180f, () => SwitchTab(false));
            tabMyRoadsBtn.height = 30f;

            designerTabContent = AddUIComponent<UIPanel>();
            designerTabContent.width = width; designerTabContent.height = height - 82f;
            designerTabContent.relativePosition = new Vector3(0f, 82f);

            myRoadsTabContent = AddUIComponent<UIPanel>();
            myRoadsTabContent.width = width; myRoadsTabContent.height = height - 82f;
            myRoadsTabContent.relativePosition = new Vector3(0f, 82f);
            myRoadsTabContent.Hide();

            BuildTopAndMiddleSections();
            BuildPreviewAndBottomSection();
            BuildMyRoadsLibrarySection();
            LoadPreset(1);
            SwitchTab(true);
        }

        private void SwitchTab(bool showDesigner)
        {
            if (showDesigner)
            {
                designerTabContent.Show();
                myRoadsTabContent.Hide();
                tabDesignerBtn.color = new Color32(95, 165, 255, 255);
                tabMyRoadsBtn.color = new Color32(180, 190, 205, 255);
            }
            else
            {
                designerTabContent.Hide();
                myRoadsTabContent.Show();
                tabDesignerBtn.color = new Color32(180, 190, 205, 255);
                tabMyRoadsBtn.color = new Color32(95, 165, 255, 255);
                RefreshMyRoadsLibrary();
            }
            UpdateSavedCountLabel();
        }

        private void UpdateSavedCountLabel()
        {
            if (tabMyRoadsBtn != null)
                tabMyRoadsBtn.text = "My Roads (" + RoadGenerator.savedRoadConfigs.Count + ")";
        }

        private void BuildTopAndMiddleSections()
        {
            UIPanel meta = Card(14f, 0f, width - 28f, 108f, new Color32(34, 41, 51, 235), designerTabContent);
            Lbl(meta, "Road Name:", 12f, 10f, 0.85f); nameField = Txt(meta, cfg.Name, 110f, 6f, 235f);
            Lbl(meta, "Speed (km/h):", 360f, 10f, 0.85f); speedField = Txt(meta, "50", 465f, 6f, 65f);

            styleLabel = Lbl(meta, "Style: City Street", 545f, 10f, 0.85f);
            Btn(meta, "Switch", 665f, 6f, 75f, () => {
                cfg.Style = (RoadBaseStyle)(((int)cfg.Style + 1) % 3);
                styleLabel.text = "Style: " + (cfg.Style == RoadBaseStyle.Highway ? "Highway" : cfg.Style == RoadBaseStyle.Rural ? "Rural" : "City Street");
                DrawRealisticRoad();
            });

            Lbl(meta, "Description:", 12f, 44f, 0.85f); descField = Txt(meta, cfg.Description, 110f, 40f, 630f);
            Lbl(meta, "Quick Presets:", 12f, 78f, 0.85f);
            Btn(meta, "2-Lane Street", 125f, 74f, 130f, () => LoadPreset(1));
            Btn(meta, "4-Lane Boulevard", 262f, 74f, 145f, () => LoadPreset(2));
            Btn(meta, "Bus & Bike Ave", 414f, 74f, 145f, () => LoadPreset(3));
            Btn(meta, "3-Lane Highway", 566f, 74f, 145f, () => LoadPreset(4));

            UIPanel pal = Card(14f, 114f, width - 28f, 112f, new Color32(34, 41, 51, 235), designerTabContent);
            Lbl(pal, "ADD ROAD COMPONENTS (Click to Append Lane or Median)", 12f, 8f, 0.82f);

            float x = 12f;
            Btn(pal, "+ Car (Fwd)", x, 34f, 116f, () => AddSlot(CustomLaneType.CarA)); x += 122f;
            Btn(pal, "+ Car (Back)", x, 34f, 116f, () => AddSlot(CustomLaneType.CarB)); x += 122f;
            Btn(pal, "+ Bus (Fwd)", x, 34f, 116f, () => AddSlot(CustomLaneType.BusA)); x += 122f;
            Btn(pal, "+ Bus (Back)", x, 34f, 116f, () => AddSlot(CustomLaneType.BusB)); x += 122f;
            Btn(pal, "+ Bike (Fwd)", x, 34f, 116f, () => AddSlot(CustomLaneType.BikeA)); x += 122f;
            Btn(pal, "+ Bike (Back)", x, 34f, 116f, () => AddSlot(CustomLaneType.BikeB));

            x = 12f;
            Btn(pal, "+ Tram Lane", x, 70f, 116f, () => AddSlot(CustomLaneType.TramA)); x += 122f;
            Btn(pal, "+ Sidewalk", x, 70f, 116f, () => AddSlot(CustomLaneType.Sidewalk)); x += 122f;
            Btn(pal, "+ Parking", x, 70f, 116f, () => AddSlot(CustomLaneType.Parking)); x += 122f;
            Btn(pal, "+ Grass Med", x, 70f, 116f, () => AddSlot(CustomLaneType.GrassMedian)); x += 122f;
            Btn(pal, "+ Tree Strip", x, 70f, 116f, () => AddSlot(CustomLaneType.TreeStrip)); x += 122f;
            Btn(pal, "Clear All", x, 70f, 116f, () => { cfg.Lanes.Clear(); selectedIndex = -1; DrawRealisticRoad(); });
        }
    }
}
