using System.Xml.Linq;
using Serilog;
using Uranium.Game.Enum;

namespace Uranium.Game.Map.Data
{
    public class MineData : BuildingData
    {
        public bool stop { get; set; } = true;
        public int p1 { get; set; } = 0;
        public int p2 { get; set; } = 0;
        public int cost { get; set; } = 0;
        public int new_p2 { get; set; } = 0;
    }
}