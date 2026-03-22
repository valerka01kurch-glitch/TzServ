using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Uranium.Game.Battles;

namespace Uranium.Messages.Outgoing.GameServer.Battle
{
    internal class Turn : PacketOut
    {
        public Turn() : base("TURN")
        {
        }

        public Turn AddInfo(int Turn, int Time)
        {
            XElement.Add(new XAttribute("turn", Turn));
            XElement.Add(new XAttribute("time", DateTimeOffset.Now.ToUnixTimeSeconds()));
            XElement.Add(new XAttribute("t", Time));

            return this;
        }

        public Turn AddW(string w)
        {
            XElement.Add(new XAttribute("w", w));

            return this;
        }
    }
}