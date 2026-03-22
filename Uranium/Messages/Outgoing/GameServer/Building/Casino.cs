using System.Xml.Linq;
using Uranium.Game.Map.Data;
using Uranium.Game.Users;

namespace Uranium.Messages.Outgoing.GameServer.Building
{
    internal class Casino : PacketOut
    {
        public Casino() : base("CS")
        {
        }

        public Casino AddInfo(CasinoData buildingData, int cash1, int cash2)
        {
            XElement.Add(new XAttribute("cash1", cash1));
            XElement.Add(new XAttribute("cash2", cash2));
            XElement.Add(new XAttribute("minFond1", buildingData.minFond1));
            XElement.Add(new XAttribute("minFond2", buildingData.minFond2));

            return this;
        }

        public Casino AddGameCash(User user)
        {
            //XElement.Add(new XAttribute("passCount", 1));
            XElement.Add(new XAttribute("gameCash", user.CasinoCopper + "," + user.CasinoSilver));

            return this;
        }
    }
}