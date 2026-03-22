namespace Uranium.Game.Battles.BattleActions
{
    public class FireAction : BattleAction
    {
        public long id { get; set; } = -1;
        public int type { get; set; } = -1;
        public int x { get; set; } = -1;
        public int y { get; set; } = -1;
        public long perk { get; set; } = -1;
        public string to { get; set; } = "";
        public int region { get; set; } = -1;
        public string txt { get; set; } = "";
        public string pet { get; set; } = "";
    }
}