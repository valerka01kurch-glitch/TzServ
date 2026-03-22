using System.Xml.Linq;
using Uranium.Game.Enum;

namespace Uranium.Messages.Outgoing.GameServer.Character.Money
{
    internal class DecMoney : PacketOut
    {
        public DecMoney() : base("DM")
        {
        }

        public DecMoney AddC(double c, int m)
        {
            XElement.Add(new XAttribute("c", c));
            XElement.Add(new XAttribute("m", m));

            return this;
        }
    }
}