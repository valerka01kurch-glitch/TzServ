using System.Xml.Linq;

namespace Uranium.Messages.Outgoing.ChatServer
{
    internal class Chat : PacketOut
    {
        public Chat() : base("CHAT")
        {
        }

        public Chat AddServer(string server)
        {
            XElement.Add(new XAttribute("server", server));

            return this;
        }

        public Chat AddSes(string ses)
        {
            XElement.Add(new XAttribute("ses", ses));

            return this;
        }
    }
}