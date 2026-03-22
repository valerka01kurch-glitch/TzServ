using Uranium.Game.Users;
using Uranium.Messages.Outgoing.GameServer.Character;

namespace Uranium.Messages.Incoming.GameServer.Character
{
    internal class GetInfo : PacketIn
    {
        public override void Handle()
        {
            var login = XElement.Attribute("login")?.Value;

            var user = UserManager.UserGet(login);

            if (user == null)
            {
                Connection.SendData(new NoUser().AddLogin(login));
            }
            else
            {
                if (XElement.Attribute("details") != null)
                    Connection.SendData(new UserParam().AddDetails(user));
                else
                {
                    Connection.SendData(new UserParam().AddUser(user));
                }
            }
        }
    }
}