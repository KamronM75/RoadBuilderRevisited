using ColossalFramework.UI;
using ICities;
using UnityEngine;

namespace MyRoadBuilder
{
    public class ModInfo : IUserMod
    {
        public string Name => "Road Builder Revisited (Working Replacement)";
        public string Description => "Create custom roads visually in-game and export them to your city or Steam Workshop. No external app needed.";
    }

    public class RoadBuilderLoader : LoadingExtensionBase
    {
        private static UIButton toggleBtn;
        private static RoadBuilderPanel studioPanel;

        public override void OnLevelLoaded(LoadMode mode)
        {
            if (mode != LoadMode.LoadGame && mode != LoadMode.NewGame) return;

            UIView view = UIView.GetAView();
            if (view == null) return;

            if (studioPanel == null)
            {
                studioPanel = view.AddUIComponent(typeof(RoadBuilderPanel)) as RoadBuilderPanel;
                if (studioPanel != null) studioPanel.Hide();
            }

            if (toggleBtn == null)
            {
                toggleBtn = view.AddUIComponent(typeof(UIButton)) as UIButton;
                toggleBtn.text = "RB";
                toggleBtn.width = 42f;
                toggleBtn.height = 36f;
                toggleBtn.textScale = 0.95f;
                toggleBtn.normalBgSprite = "ButtonMenu";
                toggleBtn.hoveredBgSprite = "ButtonMenuHovered";
                toggleBtn.pressedBgSprite = "ButtonMenuPressed";
                toggleBtn.relativePosition = new Vector3(165f, 12f);
                toggleBtn.tooltip = "Open Road Builder Studio";
                toggleBtn.eventClick += (c, e) =>
                {
                    if (studioPanel == null) return;
                    if (studioPanel.isVisible) studioPanel.Hide();
                    else studioPanel.Show();
                };
            }
        }

        public override void OnLevelUnloading()
        {
            if (studioPanel != null) { Object.Destroy(studioPanel.gameObject); studioPanel = null; }
            if (toggleBtn != null) { Object.Destroy(toggleBtn.gameObject); toggleBtn = null; }
        }
    }
}
