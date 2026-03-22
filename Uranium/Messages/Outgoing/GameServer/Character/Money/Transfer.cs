using System.Xml.Linq;
using Uranium.Game.Enum;

namespace Uranium.Messages.Outgoing.GameServer.Character.Money
{
    internal class Transfer : PacketOut
    {
        public Transfer() : base("TRANSFER")
        {
        }

        public Transfer AddP(string p)
        {
            XElement.Add(new XAttribute("p", p));

            return this;
        }

        public Transfer AddErr(MoneyErr err)
        {
            XElement.Add(new XAttribute("err", (int) err));

            return this;
        }
    }
}