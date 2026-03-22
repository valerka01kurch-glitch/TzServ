using System.Xml.Linq;
using Uranium.Game.Enum;

namespace Uranium.Messages.Outgoing.GameServer.Character.Money
{
    internal class Ex : PacketOut
    {
        public Ex() : base("EX")
        {
        }

        public Ex AddSilv(int silv)
        {
            XElement.Add(new XAttribute("silv", silv));

            return this;
        }

        public Ex AddGold(int gold)
        {
            XElement.Add(new XAttribute("gold", gold));

            return this;
        }

        public Ex AddErr(MoneyErr err)
        {
            XElement.Add(new XAttribute("err", (int) err));

            return this;
        }
    }
}