using System.Xml.Linq;
using Uranium.Game.Map.Data;

namespace Uranium.Messages.Outgoing.GameServer.Building
{
    internal class Military : PacketOut
    {
        public Military() : base("MI")
        {
        }

        public Military AddInfo(MilitaryData buildingData, int no)
        {
            XElement.Add(new XAttribute("m", buildingData.m));
            XElement.Add(new XAttribute("no", no));
            
            return this;
        }

        public Military AddUpdate(MilitaryData buildingData, int no)
        {
            XElement.Add(new XAttribute("update", buildingData.m));
            XElement.Add(new XAttribute("no", no));

            return this;
        }

        public Military AddErr(int err)
        {
            XElement.Add(new XAttribute("err", err));

            return this;
        }
    }
}