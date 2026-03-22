namespace Uranium.Game.Battles
{
    public static class BattleUtils
    {
        public static void CaclucateNextGex(short oldX, short oldY, short direction, out short newX, out short newY)
        {

            newX = oldX;
            newY = oldY;

            switch (direction)
            {
                case 1:
                    newX--;
                    break;
                case 2:
                    newY--;
                    break;
                case 3:
                    newX++;
                    newY--;
                    break;
                case 4:
                    newX++;
                    break;
                case 5:
                    newY++;
                    break;
                case 6:
                    newX--;
                    newY++;
                    break;
            }

        }   
    }
}