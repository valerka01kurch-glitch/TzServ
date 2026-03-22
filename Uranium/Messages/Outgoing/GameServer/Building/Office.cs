using System.Xml.Linq;
using Uranium.Game.Map.Data;

namespace Uranium.Messages.Outgoing.GameServer.Building
{
    internal class Office : PacketOut
    {
        public Office() : base("OF")
        {
        }

        public Office AddInfo(OfficeData buildingData)
        {
            XElement.Add(new XAttribute("p1", buildingData.p1));
            XElement.Add(new XAttribute("p2", buildingData.p2));
            XElement.Add(new XAttribute("clan", buildingData.clan));
            XElement.Add(new XAttribute("pow", buildingData.arenda_sum));
            XElement.Add(new XAttribute("loctime", buildingData.arenda_time));
            XElement.Add(new XAttribute("upg", buildingData.upg));
            XElement.Add(new XAttribute("upg_cost", buildingData.upg_cost));
            
            return this;
        }

        public Office AddLogins(string logins)
        {
            XElement.Add(new XAttribute("logins", logins));
            
            return this;
        }

        public Office AddGo()
        {
            XElement.Add(new XAttribute("go", 1));
            
            return this;
        }

        public Office AddCode(int code)
        {
            XElement.Add(new XAttribute("code", code));
            
            return this;
        }

        public Office AddOffices(string logins)
        {
            XElement.Add(new XAttribute("logins", logins));
            
            return this;
        }
    }
}