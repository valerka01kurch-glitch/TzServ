using System.Xml.Linq;
using Uranium.Game.Map.Data;

namespace Uranium.Messages.Outgoing.GameServer.Building
{
    internal class Bank : PacketOut
    {
        public Bank() : base("BK")
        {
        }

        public Bank AddInfo(BankData buildingData, int cash1)
        {
            XElement.Add(new XAttribute("cost", buildingData.CellCost));
            XElement.Add(new XAttribute("cost2", buildingData.MonthlyCost));
            XElement.Add(new XAttribute("free", buildingData.FreeCells));
            XElement.Add(new XAttribute("cash1", cash1));

            return this;
        }

        public Bank AddCode(int code)
        {
            XElement.Add(new XAttribute("code", code));

            return this;
        }

        public Bank AddSell()
        {
            return this;
        }

        public Bank AddLoginCell()
        {
            return this;
        }
    }
}