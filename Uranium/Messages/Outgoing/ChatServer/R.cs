using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Uranium.Game.Chat;
using Uranium.Game.Users;

namespace Uranium.Messages.Outgoing.ChatServer
{
    internal class R : PacketOut
    {
        public R() : base("R")
        {
        }

        public R AddT(string roomName, List<User> users)
        {
            XElement.Add(new XAttribute("t",
                $"{roomName}\t{string.Join(",", users.Select(ChatUtils.GenerateUserLogin).ToList())}"));

            return this;
        }
    }
}