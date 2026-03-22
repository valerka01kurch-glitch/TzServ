using System.Xml.Linq;

namespace Uranium.Messages.Outgoing.GameServer.Character
{
    internal class NoUser : PacketOut
    {
        public NoUser() : base("NOUSER")
        {
        }

        public NoUser AddLogin(string login)
        {
            XElement.Add(new XAttribute("login", login));

            return this;
        }
    }
}