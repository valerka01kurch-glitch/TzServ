using System;
using System.Text;
using MySql.Data.MySqlClient;

namespace Uranium.Game.Battles
{
    public class BattleMap
    {
        public int Id { get; set; }
        public int X { get; set; } = 48;
        public int Y { get; set; } = 26;
        public string F { get; set; }
        public string rf { get; set; }

        public string V
        {
            get
            {
                StringBuilder v = new StringBuilder();
                for (int y = 0; y < Map.GetLength(1); y++)
                for (int x = 0; x < Map.GetLength(0); x++)
                    v.Append(Map[x, y]);
                return v.ToString();
            }
            set
            {
                Map = new char[X, Y];
    
                int offset = 0; 
                for (int y = 0; y < Y; y++)
                {
                    for (int x = 0; x < X; x++)
                    {
                        Map[x, y] = value[offset];
                        offset++;
                    }
                }
            }
        }

        public char[,] Map;

        public BattleMap()
        {
        }
    }
}