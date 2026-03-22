using System;
using System.Dynamic;
using System.Net.Mime;
using Uranium.Game.Items;
using Uranium.Game.Users;

namespace Uranium.Messages.Incoming.GameServer.Character.Item
{
    internal class Use : PacketIn
    {
        public override void Handle()
        {
            /*
            if (Connection.User.IsInBattle)
            {
                //new Battle.Join().Load(Connection, XElement).Handle();
                return;
            }*/

            var user = Connection.User;

            if (XElement.Attribute("neck") != null)
            {
                long neck = Convert.ToInt64(XElement.Attribute("neck")?.Value);

                var item = user.ItemGet(neck);

                bool set = XElement.Attribute("set")?.Value == "1";

                if (item == null) return;

                item.Hz = set ? "1" : "0";

                ItemManager.ItemSave(item);

                Connection.SendData(new Outgoing.GameServer.Character.Item.ChangeOne().AddItem(item));
            }
        }
    }
}