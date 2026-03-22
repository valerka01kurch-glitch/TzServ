using Uranium.Game.Map;
using Uranium.Game.Map.Data;
using Uranium.Game.Users;

namespace Uranium.Messages.Incoming.GameServer.Building.Arena
{
    internal class Find : PacketIn
    {
        public override void Handle()
        {
            User user = Connection.User;
            Game.Map.MapBuilding mapBuilding = user.MapBuilding;

            if (mapBuilding?.Type != BuildingEnum.Arena)
                return;
            var buildingData = (ArenaData) mapBuilding.BuildingData;
            
            var bot = XElement.Attribute("bot");

            if (bot != null)
            {
                //TODO
                // input_mr_cost?
            }
        }
    }
}