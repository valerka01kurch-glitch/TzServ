using Uranium.Game.Map.Data;

namespace Uranium.Messages.Outgoing.GameServer.Building
{
    internal class RatingShop : PacketOut
    {
        public RatingShop() : base("SB")
        {
        }

        public RatingShop AddInfo(RatingShopData buildingData)
        {
            
            return this;
        }
    }
}