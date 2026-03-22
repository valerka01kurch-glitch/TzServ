using System;
using System.Collections.Generic;
using Uranium.Game.Enum;
using Uranium.Game.Items;
using Uranium.Game.Map;
using Uranium.Game.Map.Data;
using Uranium.Game.Users;
using Uranium.Messages.Outgoing.GameServer.Building;

namespace Uranium.Messages.Incoming.GameServer.Building
{
    internal class CityHall : PacketIn
    {
        public override void Handle()
        {
            User user = Connection.User;
            Game.Map.MapBuilding mapBuilding = user.MapBuilding;

            if (XElement.Attribute("ask_fastpanel_cost") != null)
                Connection.SendData(new Cityhall().AddFastpanel(0));
            else if (XElement.Attribute("fastpanel") != null)
                Connection.SendData(new Cityhall().AddCode(1));
            else if (XElement.Attribute("ask_bkgrnd_cost") != null)
                Connection.SendData(new Cityhall().AddBackgroundCost(0));
            else if (XElement.Attribute("bkgrnd") != null)
                Connection.SendData(new Cityhall().AddCode(1));
            else if (XElement.Attribute("ask_vip_cost") != null)
                Connection.SendData(new Cityhall().AddCosts(0, 0, 0, 0));
            else if (XElement.Attribute("vip") != null)
                Connection.SendData(new Cityhall().AddCode(1));
            else if (XElement.Attribute("souvenirs") != null)
                if (XElement.Attribute("extend") != null)
                    Connection.SendData(new Cityhall().AddCode(1));
                else if (XElement.Attribute("train") != null)
                    Connection.SendData(new Cityhall().AddCode(1));

            if (mapBuilding?.Type != BuildingEnum.Cityhall)
                return;
            var buildingData = (CityhallData) mapBuilding.BuildingData;
            bool owner = user.CheckBuildMaster(mapBuilding.X, mapBuilding.Y, mapBuilding.Z);

            if (XElement.Attribute("get") != null)
            {
                if (!owner) return;

                int get = Convert.ToInt32(XElement.Attribute("get")?.Value);

                if (mapBuilding.CashEdit(-get))
                {
                    user.CashEdit(get, 1);
                }
            }
            else if (XElement.Attribute("p1") != null)
            {
                double p1 = Convert.ToDouble(XElement.Attribute("p1")?.Value);
                double p2 = Convert.ToDouble(XElement.Attribute("p2")?.Value);
                double d1 = Convert.ToDouble(XElement.Attribute("d1")?.Value);
                double ds = Convert.ToDouble(XElement.Attribute("ds")?.Value);
                string m1 = XElement.Attribute("m1")?.Value;
                bool o = XElement.Attribute("o")?.Value == "1";

                buildingData.p1 = p1;
                buildingData.p2 = p2;
                buildingData.d1 = d1;
                buildingData.ds = ds;
                buildingData.m1 = m1;
                buildingData.o = o;
                mapBuilding.SaveData();
            }
            else if (XElement.Attribute("citizenship") != null)
            {
                if (user.CashEdit(-buildingData.p1))
                {
                    int img = Convert.ToInt32(XElement.Attribute("img")?.Value);
                    if ((user.Man == 0 && img >= 1 && img <= 7) || (user.Man == 1 && img >= 1 && img <= 9))
                    {
                        if (user.Man == 0)
                        {
                            user.Img = "girl" + img;
                        }
                        else
                        {
                            user.Img = "man" + img;
                        }
                    }

                    user.UpdateInDb(new Dictionary<string, object> {{"Img", user.Img}});

                    var passItem = user.ItemCreate(ItemManager.ItemDesignGet(ItemManager.PasspordId), false, false);
                    passItem.Dt = DateTimeOffset.UtcNow.AddMonths(1).ToUnixTimeSeconds();
                    passItem.Res = buildingData.City;
                    user.ItemAdd(passItem, true, true);
                }

                Connection.SendData(new Cityhall().AddCode(0));
            }
            else if (XElement.Attribute("tax") != null)
            {
                if (user.CashEdit(-buildingData.p2))
                {
                }

                Connection.SendData(new Cityhall().AddCode(0));
            }
            else
            {
                Connection.SendData(new Cityhall().AddInfo(buildingData, mapBuilding.Cash));
            }
        }
    }
}