using System;
using Uranium.Game.Items;
using Uranium.Game.Users;

namespace Uranium.Messages.Incoming.GameServer.Character.Item
{
    internal class Unload : PacketIn
    {
        public override void Handle()
        {
            var user = Connection.User;
            if (user.IsInBattle)
            {
                new Battle.Unload().Load(Connection, XElement).Handle();
                return;
            }
            
            long id1 = Convert.ToInt64(XElement.Attribute("id")?.Value);
            long id2 = Convert.ToInt64(XElement.Attribute("id2")?.Value);
            
            ItemHelper.Unload(user, id1, id2);
        }
    }
}