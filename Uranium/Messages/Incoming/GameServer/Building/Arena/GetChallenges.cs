using Uranium.Game.Map;
using Uranium.Game.Map.Data;
using Uranium.Game.Users;
using Uranium.Messages.Outgoing.GameServer.Building.Arena;

namespace Uranium.Messages.Incoming.GameServer.Building.Arena
{
    internal class GetChallenges : PacketIn
    {
        public override void Handle()
        {
            User user = Connection.User;
            Game.Map.MapBuilding mapBuilding = user.MapBuilding;

            if (mapBuilding?.Type != BuildingEnum.Arena)
                return;
            var buildingData = (ArenaData) mapBuilding.BuildingData;

            var a = new C().AddId(user.Room);

            if (user.Room == 1100)
            {
                a.AddRating("");
            }
            
            
            Connection.SendData(a);
        }
    }
}