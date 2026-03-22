using System;

namespace Uranium.Game.Items
{
    public class ItemDamage
    {
        public DamageType type;
        public short min;
        public short max;

        public ItemDamage(string data)
        {
            switch (data[0])
            {
                case 'S':
                    type = DamageType.Shock;
                    break;
                case 'E':
                    type = DamageType.Energy;
                    break;
                case 'O':
                    type = DamageType.Poison;
                    break;
                case 'B':
                    type = DamageType.Burn;
                    break;
                case 'D':
                    type = DamageType.Blindness;
                    break;
                case 'P':
                    type = DamageType.Paralyze;
                    break;
                case 'N':
                    type = DamageType.Panic;
                    break;
                case 'H':
                    type = DamageType.Hallucinations;
                    break;
                case 'C':
                    type = DamageType.Contusion;
                    break;
                case 'Z':
                    type = DamageType.Zombie;
                    break;
                case 'I':
                    type = DamageType.Bio;
                    break;
            }

            var split = data.Substring(1).Split('-');
            min = Convert.ToInt16(split[0]);
            max = Convert.ToInt16(split[1]);
        }

        public ItemDamage()
        {
            
        }
    }
}