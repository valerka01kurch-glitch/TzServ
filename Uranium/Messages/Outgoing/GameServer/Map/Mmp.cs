using System.Collections.Generic;
using Uranium.Game.Map;

namespace Uranium.Messages.Outgoing.GameServer.Map
{
    internal class Mmp : PacketOut
    {
        public Mmp() : base("MMP")
        {
        }

        public Mmp AddLocations(List<Location> locations)
        {
            foreach (var location in locations)
                if (location != null)
                    XElement.Add(location.GetXElement());

            return this;
        }
    }
}