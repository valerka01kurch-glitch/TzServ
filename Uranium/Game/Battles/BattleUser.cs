using System.Collections.Generic;
using System.Xml.Linq;
using System.Xml.Serialization;
using Uranium.Game.Battles.BattleActions;
using Uranium.Game.Users;
using Uranium.Messages;
using Uranium.Messages.Outgoing.GameServer.Battle;

namespace Uranium.Game.Battles
{
    public class BattleUser
    {
        public User user { get; set; }
        public string Login { get; set; }
        public BattleTurnStage BattleTurnStage = BattleTurnStage.Thinking;
        public short Side { get; set; }
        public short Bx { get; set; }
        public short By { get; set; }
        public short Direct { get; set; }
        public int Run { get; set; }
        public short Block { get; set; }
        public bool JustEntered { get; set; } = true;
        public List<BattleAction> BattleActionIns = new List<BattleAction>();
        public List<Action> BattleActionOuts = new List<Action>();

        public int NextSF { get; set; } = 0;
        
        public int OD { get; set; } = 1000;
        public int WalkLimit { get; set; } = 10;
        public int HealHPLeft { get; set; } = 100;
        public bool active { get; set; } = true;

        public void CalculateStats()
        {
            
        }
        public void BattleActionInAdd(BattleAction battleAction)
        {
            BattleActionIns.Add(battleAction);
        }

        public void BattleActionOutAdd(Action battleActionOut)
        {
            BattleActionOuts.Add(battleActionOut);
        }
    }
}