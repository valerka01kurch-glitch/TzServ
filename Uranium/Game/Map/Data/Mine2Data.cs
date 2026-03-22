using System.Xml.Linq;
using Serilog;
using Uranium.Game.Enum;

namespace Uranium.Game.Map.Data
{
    public class Mine2Data : BuildingData
    {
        public int side { get; set; } = 0;
        public int map_size { get; set; } = 3;

        public string map { get; set; } = "012" +
                                          "345" +
                                          "abc";
    }
}