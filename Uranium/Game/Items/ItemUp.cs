using System;

namespace Uranium.Game.Items
{
    public class ItemUp
    {
        public string type;
        public short up;

        public ItemUp(string data)
        {
            var split = data.Split('=');

            type = split[0];
            up = Convert.ToInt16(split[1]);
        }

        public ItemUp()
        {
            
        }
    }
}