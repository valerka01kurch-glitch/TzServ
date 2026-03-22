using System;
using Uranium.Game.Items;
using Uranium.Game.Users;

namespace Uranium.Messages.Incoming.GameServer.Character.Item
{
    internal class TakeOff : PacketIn
    {
        public override void Handle()
        {
            User user = Connection.User;
            
            if (user.IsInBattle)
            {
                new Battle.TakeOff().Load(Connection, XElement).Handle();
                return;
            }
            
            long id = Convert.ToInt64(XElement.Attribute("id")?.Value);
            
            ItemHelper.TakeOff(user, id);
        }
    }
}