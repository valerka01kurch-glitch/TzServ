using System.Collections.Generic;
using System.Xml.Linq;
using Uranium.Game.Map.Data;
using Uranium.Net;

namespace Uranium.Messages.Outgoing.GameServer.Building
{
    internal class University : PacketOut
    {
        public University() : base("UNI")
        {
        }

        public University AddProffUp(int proffUp)
        {
            XElement.Add(new XAttribute("proffUp", proffUp));

            return this;
        }

        public University AddProffDown(int proffDown)
        {
            XElement.Add(new XAttribute("proffDown", proffDown));

            return this;
        }

        public University AddInfo(int pro, UniversityData buildingData)
        {
            XElement.Add(new XAttribute("pro", pro));
            XElement.Add(new XAttribute("m", buildingData.QuestPrice));

            foreach (var i in buildingData.ProPrices)
            {
                XElement.Add(new XAttribute("m" + i.Key, i.Value));
            }

            return this;
        }

        public University AddErr(int err)
        {
            XElement.Add(new XAttribute("err", err));

            return this;
        }
    }
}