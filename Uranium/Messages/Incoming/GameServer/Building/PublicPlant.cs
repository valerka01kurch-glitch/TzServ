using System;
using System.Collections.Generic;
using System.Linq;
using Serilog;
using Uranium.Game.Enum;
using Uranium.Game.Items;
using Uranium.Game.Map;
using Uranium.Game.Map.Data;
using Uranium.Game.Users;
using Uranium.Messages.Outgoing.GameServer.Character.Money;

namespace Uranium.Messages.Incoming.GameServer.Building
{
    internal class PublicPlant : PacketIn
    {
        public override void Handle()
        {
            User user = Connection.User;
            Game.Map.MapBuilding mapBuilding = user.MapBuilding;

            if (mapBuilding?.Type != BuildingEnum.PublicPlant)
                return;
            var buildingData = (PublicPlantData) mapBuilding.BuildingData;

            if (XElement.Attribute("full") != null)
            {
                var categories = new Dictionary<char, int>();

                foreach (var item in ItemManager.ItemsPublicFactory.Values)
                {
                    var cat = item.ItemDesign.ItemCategory;

                    if (categories.ContainsKey(cat))
                    {
                        categories[cat]++;
                    }
                    else
                    {
                        categories.Add(cat, 1);
                    }
                }

                var full = new List<string>();
                foreach (KeyValuePair<char, int> category in categories)
                {
                    full.Add(category.Key + ":" + category.Value);
                }

                Connection.SendData(new Outgoing.GameServer.Building.PublicPlant().AddFull(string.Join(',', full)));
            }
            else if (XElement.Attribute("c") != null)
            {
                char c = Convert.ToChar(XElement.Attribute("c").Value);
                int p = Convert.ToInt32(XElement.Attribute("p").Value);
                string s = "";
                if (XElement.Attribute("s") != null)
                {
                    s = XElement.Attribute("s").Value;
                }

                var items = new List<Item>();

                int toSkip = p * 8;

                foreach (Item item in ItemManager.ItemsPublicFactory.Values)
                {
                    if (item.ItemDesign.ItemCategory == c)
                    {
                        if (toSkip != 0)
                        {
                            toSkip--;
                            continue;
                        }

                        items.Add(item);
                    }

                    if (items.Count >= 8) break;
                }

                Connection.SendData(
                    new Outgoing.GameServer.Building.PublicPlant().AddC(c, s, p,
                        items));
            }
            else if (XElement.Attribute("s_cost") != null)
            {
                long id = Convert.ToInt64(XElement.Attribute("id").Value);

                if (!ItemManager.ItemsPublicFactory.ContainsKey(id))
                {
                    Connection.SendData(
                        new Outgoing.GameServer.Building.PublicPlant().AddErr(1));
                    return;
                }

                Item item = ItemManager.ItemsPublicFactory[id];

                Connection.SendData(
                    new Outgoing.GameServer.Building.PublicPlant().AddSCost(id, 0, item.Cost, 0));
            }
            else if (XElement.Attribute("buySilver") != null)
            {
                long buySilver = Convert.ToInt64(XElement.Attribute("buySilver").Value);
                double cost = Convert.ToDouble(XElement.Attribute("cost").Value);
                int count = Convert.ToInt32(XElement.Attribute("count").Value);
                int money = Convert.ToInt32(XElement.Attribute("money").Value);

                if (!ItemManager.ItemsPublicFactory.ContainsKey(buySilver))
                {
                    Connection.SendData(
                        new Outgoing.GameServer.Building.PublicPlant().AddErr(1));
                    return;
                }

                Item item = ItemManager.ItemsPublicFactory[buySilver];

                if (item.Cost != cost)
                {
                    Connection.SendData(
                        new Outgoing.GameServer.Building.PublicPlant().AddErr(1));
                    return;
                }

                if (money != 3)
                {
                    Connection.SendData(
                        new Outgoing.GameServer.Building.PublicPlant().AddErr(1));
                    return;
                }

                if (count < 1)
                {
                    Connection.SendData(
                        new Outgoing.GameServer.Building.PublicPlant().AddErr(1));
                    return;
                }

                double price = count * cost;

                if (price > user.Gold)
                {
                    Connection.SendData(
                        new Outgoing.GameServer.Building.PublicPlant().AddErr(1));
                    return;
                }

                user.Gold -= price;
                user.UpdateInDb("Gold", user.Gold);

                Connection.SendData(new DecMoney().AddC(price, money));


                if (item.ItemDesign.IsCountable())
                {
                    user.ItemCreate(item.ItemDesign, true, true, count);
                }
                else
                {
                    for (int i = 0; i < count; i++)
                    {
                        user.ItemCreate(item.ItemDesign, true, true);
                    }
                }

                Connection.SendData(
                    new Outgoing.GameServer.Building.PublicPlant().AddErr(6));
            }
            else if (XElement.Attribute("job") != null)
            {
                long job = Convert.ToInt64(XElement.Attribute("job").Value);

                if (!ItemManager.ItemsPublicFactory.ContainsKey(job))
                {
                    Connection.SendData(
                        new Outgoing.GameServer.Building.PublicPlant().AddErr(1));
                    return;
                }

                Item item = ItemManager.ItemsPublicFactory[job];

                user.ItemCreate(item.ItemDesign, true, true);

                Connection.SendData(
                    new Outgoing.GameServer.Building.PublicPlant().AddErr(6));
            }
        }
    }
}