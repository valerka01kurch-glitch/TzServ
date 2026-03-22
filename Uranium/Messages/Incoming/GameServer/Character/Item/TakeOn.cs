using System;
using Uranium.Game.Items;
using Uranium.Game.Users;

namespace Uranium.Messages.Incoming.GameServer.Character.Item
{
    internal class TakeOn : PacketIn
    {
        public override void Handle()
        {
            var user = Connection.User;
            
            if (user.IsInBattle)
            {
                new Battle.TakeOn().Load(Connection, XElement).Handle();
                return;
            }
            
            long id = Convert.ToInt64(XElement.Attribute("id")?.Value);
            var slot = XElement.Attribute("slot")?.Value;
            
            ItemHelper.TakeOn(user, id, slot);
        }
    }
}