using System;
using Uranium.Game.Items;
using Uranium.Game.Users;

namespace Uranium.Messages.Incoming.GameServer.Character.Item
{
    internal class ToSection : PacketIn
    {
        public override void Handle()
        {
            var user = Connection.User;

            if (user.IsInBattle)
            {
                new Battle.ToSection().Load(Connection, XElement).Handle();
                return;
            }

            long id = Convert.ToInt64(XElement.Attribute("id")?.Value);
            var section = XElement.Attribute("section")?.Value;
            double cost = Convert.ToDouble(XElement.Attribute("cost")?.Value);

            ItemHelper.ToSection(user, id, section, cost);
        }
    }
}