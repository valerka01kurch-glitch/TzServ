using System.Xml.Linq;

namespace Uranium.Messages.Outgoing.GameServer.PDA
{
    internal class Pservice : PacketOut
    {
        public Pservice() : base("PSERVICE")
        {
        }

        public Pservice AddPriceList(string priceList)
        {
            XElement.Add(new XAttribute("price_list", priceList));

            return this;
        }

        public Pservice AddQuest(int quest)
        {
            XElement.Add(new XAttribute("getQuest", 1));
            XElement.Add(new XAttribute("quest", quest));

            return this;
        }

        public Pservice AddCode(int code)
        {
            XElement.Add(new XAttribute("code", code));

            return this;
        }
    }
}