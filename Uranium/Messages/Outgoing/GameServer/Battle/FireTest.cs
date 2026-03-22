using System.Security;
using System.Xml.Linq;
using Uranium.Game.Battles;

namespace Uranium.Messages.Outgoing.GameServer.Battle
{
    public class FireTest : PacketOut
    {
        public FireTest() : base("FIRETEST")
        {
        }

        public FireTest AddMap(string map)
        {
            XElement.Add(new XAttribute("map", map));

            return this;
        }
    }
}