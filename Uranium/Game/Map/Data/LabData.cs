using System.Xml.Linq;
using Serilog;
using Uranium.Game.Enum;

namespace Uranium.Game.Map.Data
{
    public class LabData : BuildingData
    {
        public bool remove { get; set; } = false;
        public string res { get; set; } = "";
        public int p1 { get; set; } = 0;
        public int p2 { get; set; } = 0;
        public bool fe { get; set; } = false;
        public int p2_txt { get; set; } = 0;
        public int ch { get; set; } = 0;
        public int t1 { get; set; } = 0;
        public int t2 { get; set; } = 0;
        public int nc { get; set; } = 0;
        public int nc2 { get; set; } = 0;
    }
}