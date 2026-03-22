namespace Uranium.Game.Users
{
    public static class UserFracHelper
    {
        private static readonly int[] Levels =
        {
            0,
            100,2000,4000,6000,8000,10000
        };
        
        public static short GetLevelByPoints(int points)
        {
            short level = 0;

            for (short i = 0; i < Levels.Length; i++)
                if (points >= Levels[i])
                    level = (short) (i + 1);
                else
                    break;

            return level;
        }

        public static int GetPrevLevelExp(int points)
        {
            var exp = 0;

            foreach (var level in Levels)
                if (points >= level)
                    exp = level;
                else
                    break;

            return exp;
        }

        public static int GetNextLevelExp(int points)
        {
            var exp = 0;

            foreach (var level in Levels)
                if (points < level)
                {
                    exp = level;
                    break;
                }

            return exp;
        }
    }
}