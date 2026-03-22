using System;
using Uranium.Game.Enum;

namespace Uranium.Messages.Incoming.GameServer.Character
{
    internal class Skill : PacketIn
    {
        public override void Handle()
        {
            var by_skill = XElement.Attribute("by_skill")?.Value;
            var price = XElement.Attribute("price")?.Value;
            var qty = XElement.Attribute("qty")?.Value;

            if (by_skill == null)
            {
                var user = Connection.User;

                Connection.SendData(new Outgoing.GameServer.Character.Skill().AddPrice());
            }
            else
            {
                var skillId = Convert.ToInt32(by_skill);
                var price_int = Convert.ToInt32(qty);
                var quantity = Convert.ToInt32(qty);

                Connection.SendData(new Outgoing.GameServer.Character.Skill().AddErr(SkillErrEnum.Close));
            }
        }
    }
}