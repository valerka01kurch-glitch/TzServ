namespace Uranium.Game.Users
{
    public static class UserLevelHelper
    {
        private static readonly int[] Levels =
        {
            0,
            800,
            4000,
            9600,
            19200,
            32000,
            52600,
            85000,
            155000,
            375000,
            800000,
            1900000,
            4300000,
            9500000,
            21000000,
            45000000,
            93000000,
            190000000,
            370000000
        };

        private static readonly int[] PvpRanks =
        {
            0,
            250,
            1000,
            5000,
            25000,
            100000,
            500000,
            1000000,
            2000000,
            4000000,
            6000000,
            8000000
        };

        private static readonly int[] PveRanks =
        {
            0,
            20,
            60,
            120,
            250,
            600,
            1100,
            1800,
            2500,
            3200,
            4000,
            5000,
            6000,
            7200,
            10000,
            15000,
            30000,
            50000,
            75000
        };

        public static int GetLevelByPoints(int points)
        {
            var level = 0;

            for (var i = 0; i < Levels.Length; i++)
                if (points >= Levels[i])
                    level = i + 1;
                else
                    break;

            return level;
        }

        public static int GetPvpRankByPoints(int points)
        {
            var level = 0;

            for (var i = 0; i < PvpRanks.Length; i++)
                if (points >= PvpRanks[i])
                    level = i+1;
                else
                    break;

            return level;
        }

        public static int GetPveRankByPoints(int points)
        {
            var level = 0;

            for (var i = 0; i < PveRanks.Length; i++)
                if (points >= PveRanks[i])
                    level = i;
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