using System.Xml.Linq;
using Uranium.Game.Users;

namespace Uranium.Messages.Outgoing.GameServer.Character
{
    internal class Baff : PacketOut
    {
        public Baff() : base("BAFF")
        {
        }

        public Baff AddPerks(User user)
        {
            XElement.Add(new XAttribute("perks", ""));

            return this;
        }
    }
}