using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Uranium.Game.Map;
using Uranium.Game.Map.Data;

namespace Uranium.Messages.Outgoing.GameServer.Map
{
    internal class BigMap : PacketOut
    {
        public BigMap() : base("BIGMAP")
        {
        }

        public BigMap AddCity(MapBuilding city)
        {
            var xElement = new XElement("city");
            xElement.Add(new XAttribute("name", ((CityhallData) city.BuildingData).City));
            xElement.Add(new XAttribute("xy", city.X + "," + city.Y));
            XElement.Add(xElement);

            return this;
        }

        public BigMap AddPortal(MapBuilding portal)
        {
            var xElement = new XElement("portal");
            xElement.Add(new XAttribute("name", portal.Txt));
            xElement.Add(new XAttribute("xy", portal.X + "," + portal.Y));
            string linked = "";

            foreach (PortalLink link in MapManager.PortalLinks.Values.Where(portalLink => portalLink.To == portal))
            {
                linked += link.From.X + "," + link.From.Y + ";";
            }

            xElement.Add(new XAttribute("linked", linked));
            XElement.Add(xElement);

            return this;
        }
    }
}