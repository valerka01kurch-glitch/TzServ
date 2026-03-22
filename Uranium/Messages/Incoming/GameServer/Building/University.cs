using System;
using System.Collections.Generic;
using System.Diagnostics;
using Uranium.Game.Enum;
using Uranium.Game.Map;
using Uranium.Game.Map.Data;
using Uranium.Game.Users;
using Uranium.Messages.Outgoing.GameServer;
using Uranium.Messages.Outgoing.GameServer.Character;

namespace Uranium.Messages.Incoming.GameServer.Building
{
    internal class University : PacketIn
    {
        public override void Handle()
        {
            User user = Connection.User;
            Game.Map.MapBuilding mapBuilding = user.MapBuilding;
            bool owner = user.CheckBuildMaster(mapBuilding.X, mapBuilding.Y, mapBuilding.Z);

            if (mapBuilding?.Type != BuildingEnum.University)
                return;
            var buildingData = (UniversityData) mapBuilding.BuildingData;
            
            if (XElement.Attribute("a") != null)
            {
                int a = Convert.ToInt32(XElement.Attribute("a")?.Value);

                switch (a)
                {
                    case 1:
                        short pro = Convert.ToInt16(XElement.Attribute("pro")?.Value);

                        user.UniQuest = pro;

                        Connection.SendData(new Outgoing.GameServer.Building.University().AddErr(0));
                        Connection.SendData(new MyParam().AddPro(user));
                        break;
                    case 2:
                        user.Pro = user.UniQuest;
                        user.ProPwr = 1;
                        user.UniQuest = 0;

                        Connection.SendData(new Outgoing.GameServer.Building.University().AddErr(0));
                        Connection.SendData(new MyParam().AddPro(user));
                        break;
                    case 3:
                        user.Pro = 0;
                        user.UniQuest = 0;

                        Connection.SendData(new Outgoing.GameServer.Building.University().AddErr(0));
                        Connection.SendData(new MyParam().AddPro(user));
                        break;
                    case 4:
                        user.ProPwr = 0;

                        Connection.SendData(new Outgoing.GameServer.Building.University().AddErr(0));
                        Connection.SendData(new MyParam().AddPro(user));
                        break;
                    case 5:
                        user.ProPwr = 1;
                        Connection.SendData(new Outgoing.GameServer.Building.University().AddErr(0));
                        Connection.SendData(new MyParam().AddPro(user));
                        break;
                }

                user.UpdateInDb(new Dictionary<string, object>
                {
                    {"Pro", user.Pro},
                    {"UniQuest", user.UniQuest},
                    {"ProPwr", user.ProPwr}
                });
            }
            else if (XElement.Attribute("set") != null)
            {
                if (!owner) return;
                int set = Convert.ToInt32(XElement.Attribute("set")?.Value);
                
                buildingData.QuestPrice = set;
                mapBuilding.SaveData();
                
            }
            else
            {
                Connection.SendData(
                    new Outgoing.GameServer.Building.University().AddInfo((int) user.Pro, buildingData));
            }
        }
    }
}