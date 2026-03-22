using System.Collections.Generic;
using System.Xml.Linq;
using Uranium.Game.Items;
using Uranium.Game.Map.Data;

namespace Uranium.Messages.Outgoing.GameServer.Building.Arena
{
    internal class C : PacketOut
    {
        public C() : base("C")
        {
        }
        public C AddId(short room)
        {
            XElement.Add(new XAttribute("id", room));
            XElement.Add(new XAttribute("s", 1));
            XElement.Add(new XAttribute("j", 3));
            XElement.Add(new XAttribute("duel", 4));
            XElement.Add(new XAttribute("g", "1,2,3"));
            XElement.Add(new XAttribute("x", 2));
            
            return this;
        }

        public C AddRating(string rating)
        {
            XElement.Add(new XAttribute("rating", rating));
            
            return this;
        }
    }
}