using System.Collections.Generic;
using System.Xml.Linq;
using Uranium.Game.BattleGrounds;

namespace Uranium.Messages.Outgoing.GameServer.PDA
{
    internal class GetH : PacketOut
    {
        public GetH() : base("GETH")
        {
        }

        public GetH AddList()
        {
            return this;
        }
    }
}