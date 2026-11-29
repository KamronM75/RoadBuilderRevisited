using ColossalFramework.UI;
using UnityEngine;

namespace MyRoadBuilder
{
    public partial class RoadBuilderPanel
    {
        private string CleanName(CustomLaneType t)
        {
            if (t == CustomLaneType.CarA || t == CustomLaneType.CarB) return "Car Lane";
            if (t == CustomLaneType.BusA || t == CustomLaneType.BusB) return "Bus Lane";
            if (t == CustomLaneType.BikeA || t == CustomLaneType.BikeB) return "Bike Lane";
            if (t == CustomLaneType.TramA || t == CustomLaneType.TramB) return "Tram Track";
            if (t == CustomLaneType.MonorailA || t == CustomLaneType.MonorailB) return "Monorail Track";
            if (t == CustomLaneType.PedestrianMall) return "Pedestrian Path";
            if (t == CustomLaneType.Parking) return "Street Parking";
            if (t == CustomLaneType.Shoulder) return "Highway Shoulder";
            if (t == CustomLaneType.GrassMedian) return "Grass Median";
            if (t == CustomLaneType.TreeStrip) return "Tree Strip";
            if (t == CustomLaneType.ConcreteMedian) return "Concrete Divider";
            return "Sidewalk";
        }

        private bool IsBarrier(CustomLaneType t) { return t == CustomLaneType.Sidewalk || t == CustomLaneType.GrassMedian || t == CustomLaneType.TreeStrip || t == CustomLaneType.ConcreteMedian; }

        private Color32 GetAsphaltColor(CustomLaneType t, bool sel)
        {
            Color32 c = new Color32(38, 40, 44, 255);
            if (t == CustomLaneType.Sidewalk) c = new Color32(178, 181, 186, 255);
            else if (t == CustomLaneType.PedestrianMall) c = new Color32(162, 148, 134, 255);
            else if (t == CustomLaneType.ConcreteMedian) c = new Color32(142, 145, 150, 255);
            else if (t == CustomLaneType.GrassMedian || t == CustomLaneType.TreeStrip) c = new Color32(54, 126, 56, 255);
            else if (t.ToString().StartsWith("Bike")) c = new Color32(36, 118, 82, 255);
            else if (t.ToString().StartsWith("Bus")) c = new Color32(132, 42, 42, 255);
            else if (t.ToString().StartsWith("Tram") || t.ToString().StartsWith("Monorail")) c = new Color32(58, 62, 70, 255);
            else if (t == CustomLaneType.Parking || t == CustomLaneType.Shoulder) c = new Color32(48, 51, 56, 255);
            return sel ? new Color32((byte)Mathf.Min(255, c.r + 38), (byte)Mathf.Min(255, c.g + 48), (byte)Mathf.Min(255, c.b + 58), 255) : c;
        }

        private UIPanel Card(float x, float y, float w, float h, Color32 col, UIComponent p = null)
        {
            UIPanel c = (p ?? this).AddUIComponent<UIPanel>();
            c.backgroundSprite = "GenericPanel"; c.color = col; c.width = w; c.height = h; c.relativePosition = new Vector3(x, y);
            return c;
        }

        private UILabel Lbl(UIComponent p, string txt, float x, float y, float scale)
        {
            UILabel l = p.AddUIComponent<UILabel>();
            l.text = txt; l.textScale = scale; l.relativePosition = new Vector3(x, y);
            return l;
        }

        private UITextField Txt(UIComponent p, string txt, float x, float y, float w)
        {
            UITextField tf = p.AddUIComponent<UITextField>();
            tf.text = txt; tf.width = w; tf.height = 28f; tf.padding = new RectOffset(6, 6, 6, 6);
            tf.normalBgSprite = "TextFieldPanel"; tf.hoveredBgSprite = "TextFieldPanelHovered"; tf.focusedBgSprite = "TextFieldPanel";
            tf.builtinKeyNavigation = true; tf.isInteractive = true; tf.readOnly = false; tf.relativePosition = new Vector3(x, y);
            return tf;
        }

        private UIButton Btn(UIComponent p, string txt, float x, float y, float w, System.Action fn)
        {
            UIButton b = p.AddUIComponent<UIButton>();
            b.text = txt; b.width = w; b.height = 28f; b.textScale = 0.8f;
            b.normalBgSprite = "ButtonMenu"; b.hoveredBgSprite = "ButtonMenuHovered";
            b.relativePosition = new Vector3(x, y); b.eventClick += (c, e) => fn();
            return b;
        }
    }
}
