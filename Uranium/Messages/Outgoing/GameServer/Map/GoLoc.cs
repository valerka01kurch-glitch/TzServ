using System.Collections.Generic;
using System.Xml.Linq;
using Uranium.Game.Map;
using Uranium.Game.Users;

namespace Uranium.Messages.Outgoing.GameServer.Map
{
    internal class GoLoc : PacketOut
    {
        public GoLoc() : base("GOLOC")
        {
        }

        public GoLoc AddN(int n)
        {
            XElement.Add(new XAttribute("n", n));

            return this;
        }

        public GoLoc AddLocations(List<Location> locations)
        {
            foreach (var location in locations)
                if (location != null)
                    XElement.Add(location.GetXElement());

            return this;
        }

        public GoLoc AddM(int m)
        {
            XElement.Add(new XAttribute("m", m));

            return this;
        }

        public GoLoc AddB(int b)
        {
            XElement.Add(new XAttribute("b", b));

            return this;
        }


        public GoLoc AddUser(User user, XElement location)
        {
            location.Add(new XElement("U"));

            return this;
        }
    }
}