namespace Uranium.Game.Items
{
    public class ItemMin
    {
        public string argument;
        public string param;
        public string[] values;
        
        public ItemMin(string data)
        {
            if (data.Contains("!"))
            {
                argument ="!";
            }
            else if (data.Contains("^"))
            {
                argument ="^";
            }
            else
            {
                argument ="=";
            }

            var dataSplit = data.Split(argument);

            param = dataSplit[0];
            values = dataSplit[1].Split('|');
        }

        public ItemMin()
        {
            
        }
    }
}