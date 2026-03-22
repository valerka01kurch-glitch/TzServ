using System.Xml.Linq;
using Uranium.Game.Map.Data;

namespace Uranium.Messages.Outgoing.GameServer.Building
{
    internal class OfficeCenter : PacketOut
    {
        public OfficeCenter() : base("NOF")
        {
        }

        public OfficeCenter AddInfo(OfficeCenterData buildingData)
        {
            
            return this;
        }

        public OfficeCenter AddSetClan(string clan)
        {
            XElement.Add(new XAttribute("setclan", clan));
            return this;
        }
    }
}