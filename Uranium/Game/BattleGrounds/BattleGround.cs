namespace Uranium.Game.BattleGrounds
{
    public class BattleGround
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Desc { get; set; } = "";
        public string Img { get; set; } = "";
        public int Time { get; set; } = 0;
        public int LeftPlayers { get; set; } = 0;
        public int LeftSec { get; set; } = 0;
        public int Wait { get; set; } = 0;
        public bool InBattle { get; set; } = false;
    }
}