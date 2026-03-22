using System.Collections.Generic;
using System.Xml.Linq;
using Serilog;
using Uranium.Game.Enum;

namespace Uranium.Game.Map.Data
{
    public class PortalData : BuildingData
    {
        public double Discount { get; set; } = 0;
        public string City { get; set; } = "";

        //public string p1 { get; set; } = "on";
        //public int p2 { get; set; } = 5;
    }
}