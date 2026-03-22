using System;
using Uranium.Game.Items;
using Uranium.Game.Users;

namespace Uranium.Messages.Incoming.GameServer.Character.Item
{
    internal class Drop : PacketIn
    {
        public override void Handle()
        {
            var user = Connection.User;
            if (user.IsInBattle)
            {
                new Battle.Drop().Load(Connection, XElement).Handle();
                return;
            }

            long id = Convert.ToInt64(XElement.Attribute("id")?.Value);
            int count = Convert.ToInt32(XElement.Attribute("count")?.Value);
            var pet = XElement.Attribute("pet")?.Value;

            ItemHelper.Drop(user, id, count);
        }
    }
}