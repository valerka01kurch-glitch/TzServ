using System;
using System.Xml.Linq;
using Uranium.Game.Enum;

namespace Uranium.Messages.Outgoing.ChatServer
{
    internal class S : PacketOut
    {
        public S() : base("S")
        {
        }

        public S AddT(string from, string text, short color, bool always, bool html)
        {
            XElement.Add(new XAttribute("t",
                $"{DateTime.Now:HH:mm} [{from}] {text}\t{(int) color}\t{(always ? 1 : 0)}\t{(html ? 1 : 0)}"));

            return this;
        }
    }
}