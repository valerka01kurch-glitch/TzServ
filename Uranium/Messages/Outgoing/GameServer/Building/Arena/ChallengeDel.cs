using System.Collections.Generic;
using System.Xml.Linq;
using Uranium.Game.Items;
using Uranium.Game.Map.Data;

namespace Uranium.Messages.Outgoing.GameServer.Building.Arena
{
    internal class ChallengeDel : PacketOut
    {
        public ChallengeDel() : base("CHALLENGEDEL")
        {
        }

        public ChallengeDel AddInfo()
        {
            XElement.Add(new XAttribute("level", 1));
            
            return this;
        }
    }
}