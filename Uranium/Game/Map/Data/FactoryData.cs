using System.Xml.Linq;
using Serilog;
using Uranium.Game.Enum;

namespace Uranium.Game.Map.Data
{
    public class FactoryData : BuildingData
    {
        public bool fe { get; set; } = false; //в первую очередь обогащеные
        public bool pack { get; set; } = false; //упаковывать
        public bool remove { get; set; } = false; // под снос
        public int p1 { get; set; } = 0;//tm
        public int p3 { get; set; } = 0;//max items
        public string res { get; set; } = "";
        public long id { get; set; } = 0;
        public string list { get; set; } = "";
    }
}