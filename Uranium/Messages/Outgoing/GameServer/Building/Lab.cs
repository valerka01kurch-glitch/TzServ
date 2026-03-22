using System.Xml.Linq;
using Uranium.Game.Map.Data;

namespace Uranium.Messages.Outgoing.GameServer.Building
{
    internal class Lab : PacketOut
    {
        public Lab() : base("LB")
        {
        }

        public Lab AddInfo(LabData buildingData)
        {
            if (buildingData.remove)
            {
                XElement.Add(new XAttribute("remove", buildingData.remove ? 1 : 0));
            }
            else
            {
                XElement.Add(new XAttribute("p1", buildingData.p1));
                XElement.Add(new XAttribute("p2", buildingData.p2));
                XElement.Add(new XAttribute("fe", buildingData.fe ? 1 : 0));
                XElement.Add(new XAttribute("p2_txt", buildingData.p2_txt));
                XElement.Add(new XAttribute("ch", buildingData.ch));
                XElement.Add(new XAttribute("t1", buildingData.t1));
                XElement.Add(new XAttribute("t2", buildingData.t2));
                XElement.Add(new XAttribute("nc", buildingData.nc));
                XElement.Add(new XAttribute("nc2", buildingData.nc2));
                XElement.Add(new XAttribute("res", buildingData.res));
            }

            return this;
        }

        public Lab AddList(string list)
        {
            XElement.Add(new XAttribute("list", list));

            return this;
        }

        public Lab AddChip(long chip)
        {
            XElement.Add(new XAttribute("chip", chip));

            return this;
        }

        public Lab AddBox()
        {
            XElement.Add(new XAttribute("box", 1));

            return this;
        }

        public Lab AddGet(string get)
        {
            XElement.Add(new XAttribute("get", get));

            return this;
        }

        public Lab AddCode(string code)
        {
            XElement.Add(new XAttribute("code", code));

            return this;
        }

        public Lab AddAskup(string askup, int mf, string range)
        {
            XElement.Add(new XAttribute("askup", askup));
            XElement.Add(new XAttribute("mf", mf));
            XElement.Add(new XAttribute("range", range));

            return this;
        }
    }
}