namespace Uranium.Game.Battles.BattleActions
{
    public class TurnAction : BattleAction
    {
        public short To { get; set; }
        public bool Free { get; set; } = false;
    }
}