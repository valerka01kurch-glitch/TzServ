using System.Xml.Linq;
using Uranium.Game.Users;

namespace Uranium.Messages.Outgoing.GameServer.Character
{
    internal class Prof : PacketOut
    {
        public Prof() : base("PROF")
        {
        }

        public Prof AddPerks(User user)
        {
            XElement.Add(new XAttribute("perks", ""));

            return this;
        }
    }
}