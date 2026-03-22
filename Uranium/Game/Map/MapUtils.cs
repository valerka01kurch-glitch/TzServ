namespace Uranium.Game.Map
{
    internal static class MapUtils
    {
        public static void GetNewCoords(int x, int y, byte tile, out int xNew, out int yNew)
        {
            xNew = x;
            yNew = y;

            switch (tile)
            {
                case 10:
                case 25:
                case 24:
                case 23:
                case 22:
                    xNew--;
                    xNew--;
                    break;
                case 11:
                case 1:
                case 4:
                case 7:
                case 21:
                    xNew--;
                    break;
                case 13:
                case 3:
                case 6:
                case 9:
                case 19:
                    xNew++;
                    break;
                case 14:
                case 15:
                case 16:
                case 17:
                case 18:
                    xNew++;
                    xNew++;
                    break;
            }

            switch (tile)
            {
                case 10:
                case 11:
                case 12:
                case 13:
                case 14:
                    yNew--;
                    yNew--;
                    break;
                case 25:
                case 1:
                case 2:
                case 3:
                case 15:
                    yNew--;
                    break;
                case 23:
                case 7:
                case 8:
                case 9:
                case 17:
                    yNew++;
                    break;
                case 22:
                case 21:
                case 20:
                case 19:
                case 18:
                    yNew++;
                    yNew++;
                    break;
            }
        }

        public static int NormalLocToLocal(int value)  // 359 => -1
        {
            if (value <= 180)
                if (value > -180)
                    return value;
                else
                    return value + 360;
            return value - 360;
            return value <= 180 ? value > -180 ? value : value + 360 : value - 360;
        }

        public static int NormalizeLoc(int value) // -1 => 359
        {
            if (value >= 0)
                if (value <= 359)
                    return value;
                else
                    return value - 360;
            return value + 360;
            return value >= 0 ? value <= 359 ? value : value - 360 : value + 360;
        }
    }
}