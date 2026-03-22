using System.Collections.Generic;
using System.Xml.Linq;
using Uranium.Game.BattleGrounds;

namespace Uranium.Messages.Outgoing.GameServer.PDA
{
    internal class Bgd : PacketOut
    {
        public Bgd() : base("BGD")
        {
        }

        public Bgd AddList(Dictionary<int, BattleGround> battleGrounds)
        {
            XElement.Add(new XAttribute("a", "list"));

            foreach (var battleGround in battleGrounds)
                AddBattleGround(battleGround.Value);

            return this;
        }

        public Bgd AddBattleGround(BattleGround battleGround)
        {
            var xElement = new XElement("B");
            xElement.Add(new XAttribute("id", battleGround.Id));
            xElement.Add(new XAttribute("name", battleGround.Name));
            xElement.Add(new XAttribute("desc", battleGround.Desc));
            xElement.Add(new XAttribute("img", battleGround.Img));
            xElement.Add(new XAttribute("time", battleGround.Time));
            xElement.Add(new XAttribute("leftPlayers", battleGround.LeftPlayers));
            xElement.Add(new XAttribute("leftSec", battleGround.LeftSec));
            xElement.Add(new XAttribute("wait", battleGround.Wait));
            xElement.Add(new XAttribute("inBattle", battleGround.InBattle ? 1 : 0));
            XElement.Add(xElement);

            return this;
        }
    }
}