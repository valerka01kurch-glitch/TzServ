using System;
using Uranium.Game.Battles;
using Uranium.Game.Battles.BattleActions;
using Uranium.Game.Users;
using Uranium.Messages.Outgoing.GameServer.Battle;

namespace Uranium.Messages.Incoming.GameServer.Battle
{
    internal class Fire : PacketIn
    {
        public override void Handle()
        {
            var user = Connection.User;
            if (!user.IsInBattle) return;

            if (XElement.Attribute("test") != null)
            {
            }

            var battleUser = Connection.User.BattleUser;
            if (battleUser.BattleTurnStage != BattleTurnStage.Started) return;

            var fire = new FireAction();

            if (XElement.Attribute("id") != null)
            {
                var id = XElement.Attribute("id")?.Value;
                if (id == "0.0")
                {
                    fire.id = 0;
                }
                else
                {
                    fire.id = Convert.ToInt64(XElement.Attribute("id")?.Value);
                }

                fire.type = Convert.ToInt32(XElement.Attribute("type")?.Value);
            }
            else if (XElement.Attribute("perk") != null)
            {
                fire.perk = Convert.ToInt64(XElement.Attribute("perk")?.Value);
            }

            if (XElement.Attribute("to") != null)
            {
                fire.to = XElement.Attribute("to")?.Value;
            }

            if (XElement.Attribute("xy") != null)
            {
                var xy = XElement.Attribute("xy")?.Value.Split(',');
                fire.x = Convert.ToInt32(xy[0]);
                fire.y = Convert.ToInt32(xy[0]);
            }

            if (XElement.Attribute("txt") != null)
            {
                fire.txt = XElement.Attribute("txt")?.Value;
            }
            if (XElement.Attribute("rg") != null)
            {
                fire.region = Convert.ToInt32(XElement.Attribute("rg")?.Value);
            }
            if (XElement.Attribute("pet") != null)
            {
                fire.pet = XElement.Attribute("pet")?.Value;
            }

            battleUser.BattleActionInAdd(fire);
        }
    }
}