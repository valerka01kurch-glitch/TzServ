using System.Collections.Generic;
using System.Xml.Linq;
using Uranium.Game.Items;
using Uranium.Game.Map.Data;
using Uranium.Game.Users;

namespace Uranium.Messages.Outgoing.GameServer.Building
{
    internal class Arsenal : PacketOut
    {
        public Arsenal() : base("AR")
        {
        }

        public Arsenal AddInfo(ArsenalData buildingData)
        {
            XElement.Add(new XAttribute("level", 1));
            
            return this;
        }

        public Arsenal AddItems(Dictionary<long, Item> items)
        {
            foreach (var item in items.Values)
            {
                XElement.Add(item.XElement);
            }
            return this;
        }
    }
}