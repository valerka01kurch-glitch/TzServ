using System.Xml.Linq;

namespace Uranium.Messages.Outgoing.GameServer.Character
{
    internal class Alert : PacketOut
    {
        public Alert() : base("ALERT")
        {
        }

        public Alert AddTxt(string txt)
        {
            XElement.Add(new XAttribute("txt", txt));

            return this;
        }
    }
}