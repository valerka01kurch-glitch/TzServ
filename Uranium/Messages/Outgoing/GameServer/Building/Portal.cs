using System.Collections.Generic;
using System.Xml.Linq;
using Uranium.Game.Map;
using Uranium.Game.Map.Data;
using Uranium.Game.Users;

namespace Uranium.Messages.Outgoing.GameServer.Building
{
    internal class Portal : PacketOut
    {
        public Portal() : base("PR")
        {
        }

        public Portal AddInfo(PortalData buildingData, int cash)
        {
            XElement.Add(new XAttribute("ds", buildingData.Discount));
            XElement.Add(new XAttribute("city", buildingData.City));
            XElement.Add(new XAttribute("p1", "on"));
            XElement.Add(new XAttribute("p2", 0));

            XElement.Add(new XAttribute("cash", cash));

            return this;
        }

        public Portal AddMybox()
        {
            XElement.Add(new XAttribute("mybox", 1));

            return this;
        }

        public Portal AddClon()
        {
            XElement.Add(new XAttribute("clon", 1));

            return this;
        }

        public Portal AddErr(int err, int tm = 0)
        {
            XElement.Add(new XAttribute("err", err));
            if (tm != 0)
                XElement.Add(new XAttribute("tm", tm));

            return this;
        }

        public Portal AddA(int a1, int a2)
        {
            XElement.Add(new XAttribute("a1", a1));
            XElement.Add(new XAttribute("a2", a2));

            return this;
        }

        public Portal AddCoords(User user)
        {
            XElement.Add(new XAttribute("X", user.X));
            XElement.Add(new XAttribute("Y", user.Y));
            XElement.Add(new XAttribute("Z", user.Z));
            XElement.Add(new XAttribute("hz", user.MapBuilding != null ? (int) user.MapBuilding.Type : 0));
            XElement.Add(new XAttribute("ROOM", user.Room));

            return this;
        }

        public Portal AddNoAnim(bool noAnim)
        {
            XElement.Add(new XAttribute("no_anim", noAnim ? 1 : 0));

            return this;
        }

        public Portal AddSn(string server)
        {
            XElement.Add(new XAttribute("sn", server));

            return this;
        }

        public Portal AddPda(string pda)
        {
            XElement.Add(new XAttribute("pda", pda));

            return this;
        }

        public Portal AddFunc(string func)
        {
            XElement.Add(new XAttribute("func", func));

            return this;
        }

        public Portal AddPortals(List<PortalLink> portals)
        {
            foreach (PortalLink portalLink in portals)
            {
                var portal = new XElement("O");
                portal.Add(new XAttribute("id", portalLink.Id));
                portal.Add(new XAttribute("txt", portalLink.To.Txt));
                portal.Add(new XAttribute("X", portalLink.To.X));
                portal.Add(new XAttribute("Y", portalLink.To.Y));
                portal.Add(new XAttribute("cost", portalLink.Cost));
                portal.Add(new XAttribute("city", ((PortalData) portalLink.To.BuildingData).City));
                portal.Add(new XAttribute("ds", ((PortalData) portalLink.To.BuildingData).Discount));
                XElement.Add(portal);
            }

            return this;
        }

        public Portal AddComein(List<PortalLink> portals)
        {
            XElement.Add(new XAttribute("comein", 1));

            foreach (PortalLink portalLink in portals)
            {
                var portal = new XElement("O");
                portal.Add(new XAttribute("id", portalLink.Id));
                portal.Add(new XAttribute("txt", portalLink.From.Txt));
                portal.Add(new XAttribute("cost", portalLink.Cost));
                XElement.Add(portal);
            }

            return this;
        }
    }
}