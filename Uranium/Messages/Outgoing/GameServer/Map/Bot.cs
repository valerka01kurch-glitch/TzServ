using System.Xml.Linq;
using Uranium.Game.Enum;
using Uranium.Game.Map;
using Uranium.Game.Users;

namespace Uranium.Messages.Outgoing.GameServer.Map
{
    internal class Bot : PacketOut
    {
        public Bot() : base("BOT")
        {
        }

        public Bot AddClear()
        {
            XElement.Add(new XAttribute("clear", 1));

            return this;
        }

        public Bot AddBot(User user)
        {
            XElement.Add(new XAttribute("addbot", user.Login));
            XElement.Add(new XAttribute("img", user.Img));
            XElement.Add(new XAttribute("ask", 1));

            return this;
        }
    }
}