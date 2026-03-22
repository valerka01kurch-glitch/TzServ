using System.Xml.Linq;
using Uranium.Game.Map.Data;

namespace Uranium.Messages.Outgoing.GameServer.Building
{
    internal class Mine2 : PacketOut
    {
        public Mine2() : base("HD")
        {
        }

        public Mine2 AddInfo(Mine2Data buildingData)
        {
            XElement.Add(new XAttribute("map", buildingData.map));
            XElement.Add(new XAttribute("map_size", buildingData.map_size));
            XElement.Add(new XAttribute("side", buildingData.side));
            
            return this;
        }

        public Mine2 AddR(short room)
        {
            XElement.Add(new XAttribute("r", room));
            
            return this;
        }

        public Mine2 AddT(int timeout)
        {
            XElement.Add(new XAttribute("t", timeout));
            
            return this;
        }

        public Mine2 AddCode(int code)
        {
            XElement.Add(new XAttribute("code", code));
            
            return this;
        }

        public Mine2 AddM(string m)
        {
            XElement.Add(new XAttribute("m", m));
            
            return this;
        }
    }
}