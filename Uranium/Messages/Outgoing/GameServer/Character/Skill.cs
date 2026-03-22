using System;
using System.Linq;
using System.Xml.Linq;
using Uranium.Game.Enum;

namespace Uranium.Messages.Outgoing.GameServer.Character
{
    internal class Skill : PacketOut
    {
        public Skill() : base("SKILL")
        {
        }

        public Skill AddErr(SkillErrEnum err)
        {
            XElement.Add(new XAttribute("err", (int) err));

            return this;
        }

        public Skill AddPrice()
        {
            int[] prices = new int[17];
            for (int i = 0; i < prices.Length; i++)
            {
                prices[i] = 0;
            }

            XElement.Add(new XAttribute("price", String.Join(';', prices)));

            return this;
        }
    }
}