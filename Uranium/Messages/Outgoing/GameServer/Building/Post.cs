using System.Xml.Linq;
using Uranium.Game.Map.Data;

namespace Uranium.Messages.Outgoing.GameServer.Building
{
    internal class Post : PacketOut
    {
        public Post() : base("PT")
        {
        }

        public Post AddInfo(PostData buildingData, int cash)
        {
            XElement.Add(new XAttribute("cash", cash));

            XElement.Add(new XAttribute("p1", buildingData.p1));
            XElement.Add(new XAttribute("p2", buildingData.p2));
            XElement.Add(new XAttribute("d1", buildingData.d1));

            return this;
        }
    }
}