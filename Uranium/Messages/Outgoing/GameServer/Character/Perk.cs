using System.Collections.Generic;
using System.Xml.Linq;

namespace Uranium.Messages.Outgoing.GameServer.Character
{
    public class Perk : PacketOut
    {
        public Perk() : base("PERK")
        {
        }

        public Perk AddList(Dictionary<long, Game.Items.Item> perks)
        {
            XElement.Add(new XAttribute("list", 1));

            foreach (KeyValuePair<long,Game.Items.Item> keyValuePair in perks)
            {
                XElement.Add(keyValuePair.Value.XElement);
            }

            return this;
        }

        public Perk AddAdd(int add, int empty_perk = 0)
        {
            XElement.Add(new XAttribute("add", add));
            XElement.Add(new XAttribute("empty_perk", empty_perk));

            return this;
        }

        public Perk AddDel(int del)
        {
            XElement.Add(new XAttribute("del", del));

            return this;
        }

        public Perk AddDel(int del, int cost2 = 0, int empty_perk = 9)
        {
            XElement.Add(new XAttribute("del", del));
            XElement.Add(new XAttribute("cost2", cost2));
            XElement.Add(new XAttribute("empty_perk", empty_perk));

            return this;
        }

        public Perk AddDelCost(int del_cost, int type = 0)
        {
            XElement.Add(new XAttribute("del_cost", del_cost));
            XElement.Add(new XAttribute("type", type));

            return this;
        }

        public Perk AddErr()
        {
            XElement.Add(new XAttribute("err", 1));

            return this;
        }
    }
}