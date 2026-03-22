using System.Xml.Linq;
using Serilog;
using Uranium.Game.Enum;

namespace Uranium.Game.Map.Data
{
    public class RefineryData : BuildingData
    {
        public double[] cost { get; set; } = {0, 0.05, 0.5, 0.3, 0.3, 0.02, 0.2, 0.05, 0.2};
    }
}