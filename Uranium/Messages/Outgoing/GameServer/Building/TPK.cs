using Uranium.Game.Map.Data;

namespace Uranium.Messages.Outgoing.GameServer.Building
{
    internal class TPK : PacketOut
    {
        public TPK() : base("TPK")
        {
        }

        public TPK AddInfo(TPKData buildingData)
        {
            return this;
        }
    }
}