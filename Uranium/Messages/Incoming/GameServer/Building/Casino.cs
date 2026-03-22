using System;
using Uranium.Game.Enum;
using Uranium.Game.Map;
using Uranium.Game.Map.Data;
using Uranium.Game.Users;

namespace Uranium.Messages.Incoming.GameServer.Building
{
    internal class Casino : PacketIn
    {
        public override void Handle()
        {
            User user = Connection.User;
            Game.Map.MapBuilding mapBuilding = user.MapBuilding;

            if (mapBuilding?.Type != BuildingEnum.Casino)
                return;
            var buildingData = (CasinoData) mapBuilding.BuildingData;

            if (XElement.Attribute("gameCash") != null)
            {
                int gameCash = Convert.ToInt32(XElement.Attribute("gameCash")?.Value);
                int m = Convert.ToInt32(XElement.Attribute("m")?.Value);
                int c = Convert.ToInt32(XElement.Attribute("c")?.Value);

                if (gameCash == 1)
                {
                    switch (m)
                    {
                        case 1:
                            if (c > 0)
                            {
                                if (user.CashEdit(-c, m))
                                {
                                    user.CashEdit(c, 4);
                                }
                            }
                            else
                            {
                                if (user.CashEdit(c, 4))
                                {
                                    user.CashEdit(-c, m);
                                }
                            }

                            break;
                        case 2:
                            if (c > 0)
                            {
                                if (user.CashEdit(-c, m))
                                {
                                    user.CashEdit(c, 5);
                                }
                            }
                            else
                            {
                                if (user.CashEdit(c, 5))
                                {
                                    user.CashEdit(-c, m);
                                }
                            }

                            break;
                    }
                }

                Connection.SendData(new Outgoing.GameServer.Building.Casino().AddGameCash(user));
            }
            else
            {
                Connection.SendData(
                    new Outgoing.GameServer.Building.Casino().AddInfo(buildingData, mapBuilding.Cash, mapBuilding.Cash2).AddGameCash(user));
            }
        }
    }
}