using System.Xml.Linq;
using Serilog;
using Uranium.Game.Enum;

namespace Uranium.Game.Map.Data
{
    public class CasinoData : BuildingData
    {
        public int minFond1 { get; set; } = 0;
        public int minFond2 { get; set; } = 0;
    }
}