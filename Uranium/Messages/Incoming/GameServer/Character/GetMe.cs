using System;
using Uranium.Messages.Outgoing.GameServer.Character;

namespace Uranium.Messages.Incoming.GameServer.Character
{
    internal class GetMe : PacketIn
    {
        public override void Handle()
        {
            var ts = (DateTime.Now.ToUniversalTime() - new DateTime(1970, 1, 1)).TotalSeconds; //1460468719

            Connection.SendData(new MyParam().AddUser(Connection.User));
            Connection.SendData(new Special()); //specializations
            Connection.SendData(new Baff());
            Connection.SendData(new Prof());
            Connection.SendData(new Skills().AddS(Connection.User));
        }
    }
}