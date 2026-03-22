using System.Xml.Linq;
using Serilog;
using Uranium.Game.Enum;

namespace Uranium.Game.Map.Data
{
    public class PostData : BuildingData
    {
        public double p1 { get; set; } = 0;
        public double p2 { get; set; } = 0;
        public double d1 { get; set; } = 0;
    }
}