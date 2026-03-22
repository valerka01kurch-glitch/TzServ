using System.Xml.Linq;

namespace Uranium.Messages.Outgoing.GameServer.Character
{
    internal class Status : PacketOut
    {
        public Status() : base("STATUS")
        {
        }

        public Status AddS(string s)
        {
            XElement.Add(new XAttribute("s", s));

            return this;
        }

        public Status AddList(string list)
        {
            XElement.Add(new XAttribute("list", list));

            return this;
        }

        public Status AddPolice(string police)
        {
            XElement.Add(new XAttribute("police", police));

            return this;
        }

        public Status AddDealer(string dealer)
        {
            XElement.Add(new XAttribute("dealer", dealer));

            return this;
        }

        public Status AddClan(string clan)
        {
            XElement.Add(new XAttribute("clan", clan));

            return this;
        }
    }
}