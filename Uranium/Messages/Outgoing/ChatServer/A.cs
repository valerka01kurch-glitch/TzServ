using System.Xml.Linq;
using Uranium.Game.Chat;
using Uranium.Game.Users;

namespace Uranium.Messages.Outgoing.ChatServer
{
    internal class A : PacketOut
    {
        public A() : base("A")
        {
        }

        public A AddT(User user)
        {
            XElement.Add(new XAttribute("t", ChatUtils.GenerateUserLogin(user)));

            return this;
        }
    }
}