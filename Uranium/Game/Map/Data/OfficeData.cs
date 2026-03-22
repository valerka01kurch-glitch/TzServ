using System.Xml.Linq;
using Serilog;
using Uranium.Game.Enum;

namespace Uranium.Game.Map.Data
{
    public class OfficeData : BuildingData
    {
        public int p1 { get; set; } = 0;
        public int p2 { get; set; } = 0;
        public string clan { get; set; } = "";
        public int arenda_sum { get; set; } = 0;
        public int arenda_time { get; set; } = 0;
        public int upg { get; set; } = 0;
        public int upg_cost { get; set; } = 0;
    }
}