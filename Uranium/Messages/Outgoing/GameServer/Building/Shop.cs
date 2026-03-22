using System.Xml.Linq;
using Uranium.Game.Map.Data;

namespace Uranium.Messages.Outgoing.GameServer.Building
{
    internal class Shop : PacketOut
    {
        public Shop() : base("SH")
        {
        }

        public Shop AddFull(ShopData buildingData)
        {
            string full = "a:4,b:5,c:6";
            string res = "";
            
            XElement.Add(new XAttribute("full", full));
            XElement.Add(new XAttribute("p1", 0)); // процент за реализацию
            XElement.Add(new XAttribute("p2", 2)); // Сколько стоит день
            XElement.Add(new XAttribute("d1", 3)); // сколько дней пытается продать
            XElement.Add(new XAttribute("res", res));
            XElement.Add(new XAttribute("ds", 5)); // скидки для граждан
            XElement.Add(new XAttribute("cash", 6)); // сколько денег

            return this;
        }

        public Shop AddLicense(ShopData buildingData)
        {
            XElement.Add(new XAttribute("license", "Hello"));

            return this;
        }
    }
}