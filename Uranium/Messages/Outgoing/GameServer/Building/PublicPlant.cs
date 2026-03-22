using System.Collections.Generic;
using System.Xml.Linq;
using Uranium.Game.Items;
using Uranium.Game.Map.Data;

namespace Uranium.Messages.Outgoing.GameServer.Building
{
    internal class PublicPlant : PacketOut
    {
        public PublicPlant() : base("FP")
        {
        }

        public PublicPlant AddFull(string full)
        {
            XElement.Add(new XAttribute("full", full));

            return this;
        }

        public PublicPlant AddC(char c, string s, int p, List<Item> items)
        {
            XElement.Add(new XAttribute("c", c)); // процент за реализацию
            XElement.Add(new XAttribute("s", s)); // Сколько стоит день
            XElement.Add(new XAttribute("p", p)); // сколько дней пытается продать
            //XElement.Add(new XAttribute("m", 3)); // сколько дней пытается продать

            foreach (var item in items)
            {
                XElement.Add(item.XElement);
            }

            return this;
        }

        public PublicPlant AddSCost(long id, double s_cost, double s_gold_cost, double gold_koef)
        {
            XElement.Add(new XAttribute("id", id));
            XElement.Add(new XAttribute("s_cost", s_cost));
            XElement.Add(new XAttribute("s_gold_cost", s_gold_cost));
            XElement.Add(new XAttribute("gold_koef", gold_koef));

            return this;
        }

        public PublicPlant AddErr(int err)
        {
            XElement.Add(new XAttribute("err", err));

            return this;
        }
    }
}