using System.Xml.Linq;
using Uranium.Game.Map.Data;

namespace Uranium.Messages.Outgoing.GameServer.Building
{
    internal class Cityhall : PacketOut
    {
        public Cityhall() : base("MR")
        {
        }

        public Cityhall AddPda(string pda) // com_MR
        {
            XElement.Add(new XAttribute("pda", pda));

            return this;
        }

        public Cityhall AddSouvenirs(string souvenirs) // что-то через запятую handler_MR
        {
            XElement.Add(new XAttribute("souvenirs", souvenirs));

            return this;
        }

        public Cityhall AddBackgroundCost(int backgroundCost)
        {
            XElement.Add(new XAttribute("bkgrnd_cost", backgroundCost));

            return this;
        }

        public Cityhall AddFastpanel(int fastpanel)
        {
            XElement.Add(new XAttribute("fastpanel", fastpanel));

            return this;
        }

        public Cityhall AddCosts(int vip, int s_time_life, int s_train_cost, int s_extend_cost)
        {
            XElement.Add(new XAttribute("vip", vip));
            XElement.Add(new XAttribute("s_time_life", s_time_life));
            XElement.Add(new XAttribute("s_train_cost", s_train_cost));
            XElement.Add(new XAttribute("s_extend_cost", s_extend_cost));

            return this;
        }

        public Cityhall AddCode(int code)
        {
            XElement.Add(new XAttribute("code", code));

            return this;
        }

        public Cityhall AddInfo(CityhallData buildingData, int cash)
        {
            XElement.Add(new XAttribute("cash", cash));

            XElement.Add(new XAttribute("p1", buildingData.p1));
            XElement.Add(new XAttribute("p2", buildingData.p2));
            XElement.Add(new XAttribute("d1", buildingData.d1));
            XElement.Add(new XAttribute("ds", buildingData.ds));
            XElement.Add(new XAttribute("m1", buildingData.m1));
            XElement.Add(new XAttribute("o", buildingData.o ? 1 : 0));
            XElement.Add(new XAttribute("sv", buildingData.City));

            return this;
        }
    }
}