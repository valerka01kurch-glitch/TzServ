using System.Linq;
using Uranium.Game.Items;

namespace Uranium.Game.Users
{
    public static class UserStatsHelper
    {
        private static readonly short[] Str =
        {
            3,
            4,
            5,
            7,
            10,
            13,
            16,
            20,
            25,
            30,
            35,
            41,
            48,
            54,
            60,
            69,
            76,
            82,
            90,
            96,
            106,
            108
        };

        private static readonly short[] Dex =
        {
            3,
            3,
            3,
            4,
            5,
            6,
            8,
            9,
            10,
            12,
            15,
            16,
            19,
            22,
            25,
            28,
            31,
            35,
            39,
            43,
            47,
            52
        };

        private static readonly short[] Int =
        {
            3,
            3,
            3,
            4,
            4,
            6,
            9,
            12,
            15,
            18,
            20,
            22,
            25,
            29,
            34,
            38,
            43,
            48,
            53,
            60,
            68,
            76
        };

        private static readonly short[] Pow =
        {
            3,
            5,
            7,
            10,
            14,
            18,
            22,
            28,
            35,
            42,
            50,
            58,
            66,
            76,
            87,
            98,
            110,
            123,
            136,
            148,
            160,
            172,
        };

        private static readonly short[] Acc =
        {
            0,
            1,
            3,
            4,
            5,
            6,
            8,
            9,
            10,
            12,
            15,
            16,
            19,
            22,
            25,
            28,
            31,
            35,
            39,
            43,
            47,
            52,
        };

        private static readonly short[] Intel =
        {
            0,
            0,
            1,
            1,
            2,
            3,
            3,
            4,
            5,
            6,
            7,
            13,
            15,
            17,
            19,
            21,
            25,
            29,
            33,
            40,
            48,
            56,
        };

        public static short GetUserStr(User user)
        {
            short result = Str[(user.Level - 1)];

            foreach (var userItem in user.ItemsOnUser().Values)
            {
                foreach (var itemUp in userItem.UpList.Where(item => item.type == "str"))
                {
                    result += itemUp.up;
                }
            }

            return result;
        }

        public static short GetUserDex(User user)
        {
            short result = Dex[(user.Level - 1)];

            foreach (var userItem in user.ItemsOnUser().Values)
            {
                foreach (var itemUp in userItem.UpList.Where(item => item.type == "dex"))
                {
                    result += itemUp.up;
                }
            }

            return result;
        }

        public static short GetUserInt(User user)
        {
            short result = Int[(user.Level - 1)];

            foreach (var userItem in user.ItemsOnUser().Values)
            {
                foreach (var itemUp in userItem.UpList.Where(item => item.type == "int"))
                {
                    result += itemUp.up;
                }
            }

            return result;
        }

        public static short GetUserPow(User user)
        {
            short result = Pow[(user.Level - 1)];

            foreach (var userItem in user.ItemsOnUser().Values)
            {
                foreach (var itemUp in userItem.UpList.Where(item => item.type == "pow"))
                {
                    result += itemUp.up;
                }
            }

            return result;
        }

        public static short GetUserAcc(User user)
        {
            short result = Acc[(user.Level - 1)];

            foreach (var userItem in user.ItemsOnUser().Values)
            {
                foreach (var itemUp in userItem.UpList.Where(item => item.type == "acc"))
                {
                    result += itemUp.up;
                }
            }

            return result;
        }

        public static short GetUserIntel(User user)
        {
            short result = Intel[(user.Level - 1)];

            foreach (var userItem in user.ItemsOnUser().Values)
            {
                foreach (var itemUp in userItem.UpList.Where(item => item.type == "intel"))
                {
                    result += itemUp.up;
                }
            }

            return result;
        }

        public static short GetUserMaxHP(User user)
        {
            short result = 100;

            foreach (var userItem in user.ItemsOnUser().Values)
            {
                foreach (var itemUp in userItem.UpList.Where(item => item.type == "maxhp"))
                {
                    result += itemUp.up;
                }
            }

            return result;
        }

        public static short GetUserMaxPsy(User user)
        {
            short result = 100;

            foreach (var userItem in user.ItemsOnUser().Values)
            {
                foreach (var itemUp in userItem.UpList.Where(item => item.type == "maxpsy"))
                {
                    result += itemUp.up;
                }
            }

            return result;
        }

        public static short GetUserMaxBio(User user)
        {
            short result = 100;

            foreach (var userItem in user.ItemsOnUser().Values)
            {
                foreach (var itemUp in userItem.UpList.Where(item => item.type == "maxbio"))
                {
                    result += itemUp.up;
                }
            }

            return result;
        }

        public static int GetUserMaxSkill(User user)
        {
            return user.Level * 10;
        }
    }
}