using System.Collections.Generic;

namespace MyRoadBuilder
{
    public enum CustomLaneType
    {
        Sidewalk, CarA, CarB, BusA, BusB, BikeA, BikeB, TramA, TramB, MonorailA, MonorailB, Parking, GrassMedian, ConcreteMedian, TreeStrip, Shoulder, PedestrianMall
    }

    public enum RoadBaseStyle { CityStreet, Highway, Rural }

    public class LaneSlot
    {
        public CustomLaneType Type;
        public float Width;
        public LaneSlot(CustomLaneType type, float width) { Type = type; Width = width; }
    }

    public class RoadDesignConfig
    {
        public string Name = "Custom Avenue";
        public string Description = "Built with My Road Builder Studio.";
        public float SpeedKmh = 50f;
        public RoadBaseStyle Style = RoadBaseStyle.CityStreet;
        public List<LaneSlot> Lanes = new List<LaneSlot>();

        public RoadDesignConfig Clone()
        {
            RoadDesignConfig copy = new RoadDesignConfig
            {
                Name = this.Name,
                Description = this.Description,
                SpeedKmh = this.SpeedKmh,
                Style = this.Style
            };
            foreach (LaneSlot s in this.Lanes)
                copy.Lanes.Add(new LaneSlot(s.Type, s.Width));
            return copy;
        }

        public static float DefaultWidth(CustomLaneType t)
        {
            if (t == CustomLaneType.Sidewalk || t == CustomLaneType.PedestrianMall) return 2.5f;
            if (t == CustomLaneType.BikeA || t == CustomLaneType.BikeB) return 2.0f;
            if (t == CustomLaneType.Parking || t == CustomLaneType.Shoulder) return 2.5f;
            if (t == CustomLaneType.GrassMedian || t == CustomLaneType.ConcreteMedian || t == CustomLaneType.TreeStrip) return 2.0f;
            return 3.5f;
        }
    }
}
