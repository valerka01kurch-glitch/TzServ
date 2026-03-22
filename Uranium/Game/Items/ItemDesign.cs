using System;
using System.Collections.Generic;
using System.Data;
using MySql.Data.MySqlClient;

namespace Uranium.Game.Items
{
    public class ItemDesign
    {
        public ItemDesign()
        {
        }

        public ItemDesign(MySqlDataReader reader)
        {
            Id = reader.GetInt32("Id");
            Category = reader.GetString("Category");
            Name = reader.GetString("Name");
            Txt = reader.GetString("Txt");

            TypePrimary = reader.GetInt16("TypePrimary");
            TypeSecondary = reader.GetInt16("TypeSecondary");

            Massa = reader.GetInt16("Massa");
            MaxQuality = reader.GetInt16("MaxQuality");
            Hint = reader.GetString("Hint");

            Nskill = reader.GetInt16("Nskill");
            OD = reader.GetInt16("OD");
            rOD = reader.GetInt16("rOD");
            MaxCount = reader.GetInt16("MaxCount");
            Calibre = reader.GetString("Calibre");
            BuildIn = reader.GetString("BuildIn");

            Shot = reader.GetString("Shot");
            Grouping = reader.GetInt16("Grouping");
            Piercing = reader.GetInt16("Piercing");
            Range = reader.GetInt16("Range");
            Radius = reader.GetInt16("Radius");
            
            lb = reader.GetInt16("lb");

            St = reader.GetString("St");
            StList = St.Split(',');

            Min = reader.GetString("Min");
            foreach (string split in Min.Split(','))
            {
                if (split.Length == 0) continue;
                ItemMin itemMin = new ItemMin(split);
                MinList.Add(itemMin);
            }

            Up = reader.GetString("Up");
            foreach (string split in Up.Split(','))
            {
                if (split.Length == 0) continue;
                ItemUp itemUp = new ItemUp(split);
                UpList.Add(itemUp);
            }

            Protect = reader.GetString("Protect");
            foreach (string split in Protect.Split(','))
            {
                if (split.Length == 0) continue;
                ItemDamage itemDamage = new ItemDamage(split);
                ProtectList.Add(itemDamage);
            }

            Damage = reader.GetString("Damage");
            foreach (string split in Damage.Split(','))
            {
                if (split.Length == 0) continue;
                ItemDamage itemDamage = new ItemDamage(split);
                DamageList.Add(itemDamage);
            }
            
            ItemCategory = 'z';

            switch (Nskill)
            {
                case 0:
                    ItemCategory = 'k';
                    break;
                case 1:
                    ItemCategory = 'p';
                    break;
                case 2:
                    ItemCategory = 'v';
                    break;
                case 3:
                    ItemCategory = 'w';
                    break;
                case 4:
                    ItemCategory = 'g';
                    break;
                case 5:
                    ItemCategory = 'e';
                    break;
                case 6:
                    ItemCategory = 'd';
                    break;
                case 7:
                    ItemCategory = 'm';
                    break;
                case 8:
                    ItemCategory = 'j';
                    break;
                case 16:
                    ItemCategory = 'x';
                    break;
            }

            switch (St)
            {
                case "A":
                    ItemCategory = 't';
                    break;
                case "B":
                    ItemCategory = 'b';
                    break;
                case "C":
                case "CDE":
                    ItemCategory = 'c';
                    break;
                case "D,E":
                    ItemCategory = 'l';
                    break;
                case "F":
                    ItemCategory = 'h';
                    break;
                case "K":
                    ItemCategory = '6'; //892
                    break;
            }

            switch (TypePrimary)
            {
                case 785:
                    ItemCategory = 'a';
                    break;
                case 801:
                    ItemCategory = 'i';
                    break;
                case 300:
                case 310:
                case 311:
                case 312:
                case 313:
                case 315:
                case 320:
                case 321:
                    ItemCategory = 'u';
                    break;
                case 811:
                case 812:
                case 813:
                case 814:
                case 815:
                case 816:
                case 817:
                    ItemCategory = 'e';
                    break;
            }
        }

        public short lb { get; set; }

        public int Id { get; set; }
        public string Category { get; set; } = "";
        public string Name { get; set; } = "";
        public string Txt { get; set; } = "";

        public short TypePrimary { get; set; }
        public short TypeSecondary { get; set; }
        
        public char ItemCategory { get; set; }

        public short Massa { get; set; }
        public short MaxQuality { get; set; }
        public string Hint { get; set; }

        public short Nskill { get; set; }
        public short OD { get; set; }
        public short rOD { get; set; }
        public short MaxCount { get; set; }
        public string Calibre { get; set; }
        public string BuildIn { get; set; }

        public string Shot { get; set; }
        public short Grouping { get; set; }
        public short Piercing { get; set; }
        public short Range { get; set; }
        public short Radius { get; set; }

        public string St { get; set; }
        public string[] StList { get; set; }


        public string Min { get; set; }
        public List<ItemMin> MinList { get; set; } = new List<ItemMin>();

        public string Up { get; set; }
        public List<ItemUp> UpList { get; set; } = new List<ItemUp>();

        public string Protect { get; set; }
        public List<ItemDamage> ProtectList { get; set; } = new List<ItemDamage>();

        public string Damage { get; set; }
        public List<ItemDamage> DamageList { get; set; } = new List<ItemDamage>();

        public bool IsCountable()
        {
            if (TypePrimary == 785)
            {
                return true;   
            }
            
            return false;
        }
    }
}