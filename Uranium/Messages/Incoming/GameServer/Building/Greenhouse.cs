using System;
using System.Collections.Generic;
using System.Linq;
using Uranium.Game.Enum;
using Uranium.Game.Items;
using Uranium.Game.Map;
using Uranium.Game.Map.Data;
using Uranium.Game.Users;
using Uranium.Messages.Incoming.MainServer;
using Uranium.Messages.Outgoing.GameServer.Character.Money;

namespace Uranium.Messages.Incoming.GameServer.Building
{
    internal class Greenhouse : PacketIn
    {
        public override void Handle()
        {
            User user = Connection.User;
            if (user.MapBuilding?.Type != BuildingEnum.Greenhouse)
                return;
            var buildingData = (GreenhouseData) user.MapBuilding.BuildingData;

            if (XElement.Attribute("souvenir") != null)
            {
                string souvenir = XElement.Attribute("souvenir").Value;

                var types = new List<string>();

                foreach (var s in souvenir.Split(','))
                {
                    var type = s;
                    if (!type.Contains('.'))
                    {
                        type += ".0";
                    }

                    if (!types.Contains(type))
                        types.Add(type);
                }

                var items = new List<Item>();

                foreach (var item in ItemManager.ItemsGreenHouse.Values)
                {
                    foreach (var type in types)
                    {
                        if (item.ItemDesign.TypePrimary + "." + item.ItemDesign.TypeSecondary == type)
                        {
                            items.Add(item);
                        }

                        break;
                    }
                }

                Connection.SendData(
                    new Outgoing.GameServer.Building.Greenhouse().AddSouvenir(souvenir,
                        items));
            }
            else if (XElement.Attribute("buy") != null)
            {
                long buy = Convert.ToInt64(XElement.Attribute("buy").Value);
                double p = Convert.ToDouble(XElement.Attribute("p").Value);

                if (!ItemManager.ItemsGreenHouse.ContainsKey(buy))
                {
                    Connection.SendData(
                        new Outgoing.GameServer.Building.PublicPlant().AddErr(1));
                    return;
                }

                Item item = ItemManager.ItemsGreenHouse[buy];

                switch (item.PriceType)
                {
                    case 1:

                        if (item.Cost > user.Copper)
                        {
                            Connection.SendData(
                                new Outgoing.GameServer.Building.Greenhouse().AddCode(1));
                            return;
                        }

                        user.Copper -= item.Cost;
                        user.UpdateInDb("Bronze", user.Copper);
                        break;
                    case 3:
                        if (item.Cost > user.Gold)
                        {
                            Connection.SendData(
                                new Outgoing.GameServer.Building.Greenhouse().AddCode(1));
                            return;
                        }

                        user.Gold -= item.Cost;
                        user.UpdateInDb("Gold", user.Gold);
                        break;
                    default:
                        Connection.SendData(
                            new Outgoing.GameServer.Building.Greenhouse().AddCode(1));
                        return;
                }

                Connection.SendData(new DecMoney().AddC(item.Cost, item.PriceType));

                user.ItemCreate(item.ItemDesign, true, true);

                Connection.SendData(
                    new Outgoing.GameServer.Building.Greenhouse().AddCode(0));
            }
            else
            {
                Connection.SendData(new Outgoing.GameServer.Building.Greenhouse());
            }
        }
    }
}