using System;
using System.Collections.Generic;
using Uranium.Game.Items;
using Uranium.Game.Users;

namespace Uranium.Messages.Incoming.GameServer.Character.Item
{
    internal class Split : PacketIn
    {
        public override void Handle()
        {
            var user = Connection.User;

            if (user.IsInBattle)
            {
                new Battle.Split().Load(Connection, XElement).Handle();
                return;
            }

            long id = Convert.ToInt64(XElement.Attribute("id")?.Value);
            int count = Convert.ToInt32(XElement.Attribute("count")?.Value);
            
            ItemHelper.Split(user, id, count);
        }
    }
}