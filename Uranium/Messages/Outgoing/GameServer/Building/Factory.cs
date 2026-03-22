using System.Xml.Linq;
using Uranium.Game.Map.Data;

namespace Uranium.Messages.Outgoing.GameServer.Building
{
    internal class Factory : PacketOut
    {
        public Factory() : base("FC")
        {
        }

        public Factory AddInfo(FactoryData buildingData)
        {
            if (buildingData.remove)
            {
                XElement.Add(new XAttribute("remove", buildingData.remove ? 1 : 0));
            }
            else
            {
                XElement.Add(new XAttribute("p1", buildingData.p1));
                XElement.Add(new XAttribute("p3", buildingData.p3));
                XElement.Add(new XAttribute("id", buildingData.id));
                XElement.Add(new XAttribute("list", buildingData.list));
                XElement.Add(new XAttribute("res", buildingData.res));
                XElement.Add(new XAttribute("fe", buildingData.fe ? 1 : 0));
                XElement.Add(new XAttribute("pack", buildingData.pack ? 1 : 0));
            }

            return this;
        }
    }
}