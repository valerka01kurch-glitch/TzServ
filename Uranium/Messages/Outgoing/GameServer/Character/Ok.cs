using System.Xml.Linq;

namespace Uranium.Messages.Outgoing.GameServer.Character
{
    internal class Ok : PacketOut
    {
        public Ok() : base("OK")
        {
        }

        public Ok AddLogin(string login)
        {
            XElement.Add(new XAttribute("l", login));

            return this;
        }

        public Ok AddSession(string session)
        {
            XElement.Add(new XAttribute("ses", session));

            return this;
        }

        public Ok AddTest(int test)
        {
            XElement.Add(new XAttribute("test", test));

            return this;
        }
    }
}