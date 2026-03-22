using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Uranium.Game.Battles;

namespace Uranium.Messages.Outgoing.GameServer.Battle
{
    internal class Bend : PacketOut
    {
        public Bend() : base("BEND")
        {
        }

        public Bend AddV(BattleEndType v)
        {
            XElement.Add(new XAttribute("v", (int)v));

            return this;
        }

        public Bend AddStop(int stop)
        {
            //b_stop	Бой закончен.
            //b_stop2	Выполнение миссии закончено.
            XElement.Add(new XAttribute("stop", stop));

            return this;
        }
    }
}