using System.Xml.Linq;
using Serilog;
using Uranium.Game.Enum;

namespace Uranium.Game.Map.Data
{
    public class CityhallData : BuildingData
    {
        public double p1 { get; set; } = 0;
        public double p2 { get; set; } = 0;
        public double d1 { get; set; } = 0;
        public double ds { get; set; } = 0;
        public string m1 { get; set; } = "";
        public bool o { get; set; } = false;
        public string City { get; set; } = "Город";
    }
}