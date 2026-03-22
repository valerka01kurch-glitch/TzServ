using System;
using Uranium.Game.Enum;
using Uranium.Game.Items;
using Uranium.Game.Map;
using Uranium.Game.Map.Data;
using Uranium.Game.Users;

namespace Uranium.Messages.Incoming.GameServer.Building
{
    internal class Arsenal : PacketIn
    {
        public override void Handle()
        {
            User user = Connection.User;
            Game.Map.MapBuilding mapBuilding = user.MapBuilding;

            if (mapBuilding?.Type != BuildingEnum.Arsenal)
                return;
            var buildingData = (ArsenalData) mapBuilding.BuildingData;

            if (XElement.Attribute("a") != null)
            {
                long a = Convert.ToInt64(XElement.Attribute("a")?.Value);
                string s = XElement.Attribute("s")?.Value;

                Item item = mapBuilding.ItemGet(a);

                if (item == null) return;

                ItemHelper.FromBuildingToUser(item, mapBuilding, user);

                ItemHelper.ToSection(user, a, s);
            }
            else if (XElement.Attribute("d") != null)
            {
                long d = Convert.ToInt64(XElement.Attribute("d")?.Value);

                Item item = user.ItemGet(d);

                if (item == null) return;

                ItemHelper.FromUserToBuilding(item, user, mapBuilding);
            }
            else
            {
                Connection.SendData(new Outgoing.GameServer.Building.Arsenal().AddInfo(buildingData)
                    .AddItems(mapBuilding.ItemsGet()));
            }
        }
    }
}