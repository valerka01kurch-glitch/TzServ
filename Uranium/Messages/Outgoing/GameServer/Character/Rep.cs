using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Uranium.Messages.Incoming.MainServer;

namespace Uranium.Messages.Outgoing.GameServer.Character
{
    internal class Rep : PacketOut
    {
        public Rep() : base("REP")
        {
        }

        public Rep AddValue(short[] rep)
        {
            var reps = new List<string>();
            for (int i = 0; i < rep.Length; i++)
            {
                if (rep[i] != 0)
                {
                    reps.Add(i + "," + rep[i]);
                }
            }

            XElement.Add(new XAttribute("value", string.Join(';', reps)));

            return this;
        }
    }
}