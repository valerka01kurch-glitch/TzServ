using System.Xml.Linq;
using Uranium.Game.Users;

namespace Uranium.Messages.Outgoing.GameServer.Character
{
    internal class UserParam : PacketOut
    {
        public UserParam() : base("USERPARAM")
        {
        }

        public UserParam AddUser(User user)
        {
            user.FillXElement(XElement);

            return this;
        }

        public UserParam AddDetails(User user)
        {
            XElement.Add(new XAttribute("details", 1));

            return this;
        }
    }
}