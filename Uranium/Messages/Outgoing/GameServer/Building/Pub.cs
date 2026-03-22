using System.Xml.Linq;
using Uranium.Game.Map.Data;

namespace Uranium.Messages.Outgoing.GameServer.Building
{
    internal class Pub : PacketOut
    {
        public Pub() : base("PB")
        {
        }

        public Pub AddInfo(PubData buildingData)
        {
            
            return this;
        }

        public Pub AddGo(short room)
        {
            XElement.Add(new XAttribute("go", room));
            
            return this;
        }
    }
}