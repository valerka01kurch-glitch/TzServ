using System.Security.AccessControl;
using System.Xml.Linq;
using Uranium.Game.Map.Data;

namespace Uranium.Messages.Outgoing.GameServer.Building
{
    internal class Mine : PacketOut
    {
        public Mine() : base("MN")
        {
        }

        public Mine AddInfo(MineData buildingData, bool owner)
        {
            XElement.Add(new XAttribute("stop", buildingData.stop ? 1 : 0));
            if (owner)
            {
                XElement.Add(new XAttribute("p1", buildingData.p1));
                XElement.Add(new XAttribute("p2", buildingData.p2));
            }
            
            return this;
        }

        public Mine AddCost(MineData buildingData)
        {
            XElement.Add(new XAttribute("cost", buildingData.cost));
            XElement.Add(new XAttribute("new_p2", buildingData.new_p2));
            
            
            return this;
        }

        public Mine AddCode(int code)
        {
            XElement.Add(new XAttribute("code", code));
            
            return this;
        }
    }
}