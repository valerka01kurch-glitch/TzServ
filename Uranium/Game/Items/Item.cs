using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Xml.Linq;
using MySql.Data.MySqlClient;
using Serilog;
using Uranium.Game.Map;
using Uranium.Game.Users;

namespace Uranium.Game.Items
{
    public class Item
    {
        public Item()
        {
        }

        public long Id { get; set; }
        public ItemDesign ItemDesign { get; set; }
        public string Section { get; set; } = "";
        public double Cost { get; set; }
        public int Count { get; set; } = 1;
        public int Quality { get; set; } = -1;
        public string Hz { get; set; } = "";
        public string Made { get; set; } = "";
        public Dictionary<long, Item> Items { get; set; } = new Dictionary<long, Item>();

        public int[] Resources { get; set; } = null;
        public string Res { get; set; } = "";
        public byte PriceType { get; set; } = 1;

        public List<ItemMin> MinList
        {
            get
            {
                var minList = new List<ItemMin>();

                minList.AddRange(ItemDesign.MinList);
                foreach (var item in Items.Values)
                {
                    foreach (var itemMin in item.MinList)
                    {
                        ItemMin existing =
                            minList.FirstOrDefault(i => i.param == itemMin.param);
                        if (existing != null)
                        {
                            existing.argument += itemMin.argument;
                        }
                        else
                        {
                            minList.Add(new ItemMin {param = itemMin.param,argument = itemMin.argument});
                        }
                    }
                }

                return minList;
            }
        }

        public List<ItemUp> UpList
        {
            get
            {
                var upList = new List<ItemUp>();

                upList.AddRange(ItemDesign.UpList);
                foreach (var item in Items.Values)
                {
                    foreach (var itemUp in item.UpList)
                    {
                        ItemUp existing =
                            upList.FirstOrDefault(i => i.type == itemUp.type);
                        if (existing != null)
                        {
                            existing.up += itemUp.up;
                        }
                        else
                        {
                            upList.Add(new ItemUp {type = itemUp.type, up = itemUp.up});
                        }
                    }
                }

                return upList;
            }
        }

        public List<ItemDamage> ProtectList
        {
            get
            {
                var protectList = new List<ItemDamage>();

                protectList.AddRange(ItemDesign.ProtectList);

                foreach (var item in Items.Values)
                {
                    foreach (ItemDamage protect in item.ProtectList)
                    {
                        ItemDamage existing =
                            protectList.FirstOrDefault(i => i.type == protect.type);
                        if (existing != null)
                        {
                            existing.min += protect.min;
                            existing.max += protect.max;
                        }
                        else
                        {
                            protectList.Add(new ItemDamage() {type = protect.type, min = protect.min, max = protect.max});
                        }
                    }
                }

                return protectList;
            }
        }

        public List<ItemDamage> DamageList
        {
            get
            {
                var damageList = new List<ItemDamage>();

                damageList.AddRange(ItemDesign.DamageList);
                foreach (var item in Items.Values)
                {
                    foreach (ItemDamage damage in item.DamageList)
                    {
                        ItemDamage existing =
                            damageList.FirstOrDefault(i => i.type == damage.type);
                        if (existing != null)
                        {
                            existing.min += damage.min;
                            existing.max += damage.max;
                        }
                        else
                        {
                            damageList.Add(new ItemDamage() {type = damage.type, min = damage.min, max = damage.max});
                        }
                    }
                }

                return damageList;
            }
        }

        public long Dt { get; set; } = 0;
        public string s3 { get; set; } = "";
        public int Massa => ItemDesign.Massa + Items.Values.Sum(Item => Item.Massa);


        private XElement _xElement = null;

        public XElement XElement
        {
            get
            {
                if (_xElement == null) GenerateXElement();

                return _xElement;
            }
        }

        public void GenerateXElement()
        {
            _xElement = new XElement("O");

            _xElement.Add(new XAttribute("id", Id));
            _xElement.Add(new XAttribute("name", $"{ItemDesign.Category}-{ItemDesign.Name}"));
            _xElement.Add(new XAttribute("txt", $"{ItemDesign.Id} {ItemDesign.Txt}"));
            _xElement.Add(new XAttribute("type", $"{ItemDesign.TypePrimary}.{ItemDesign.TypeSecondary}"));

            if (ItemDesign.St != "")
            {
                _xElement.Add(new XAttribute("st", ItemDesign.St));
            }

            if (Hz != "")
            {
                _xElement.Add(new XAttribute("hz", Hz));
            }

            if (Made != "")
            {
                _xElement.Add(new XAttribute("made", Made));
            }

            if (Massa != 0)
            {
                _xElement.Add(new XAttribute("massa", Massa));
            }

            if (ItemDesign.MaxQuality != 0)
            {
                _xElement.Add(new XAttribute("quality", Quality));
                _xElement.Add(new XAttribute("maxquality", ItemDesign.MaxQuality));
            }

            if (ItemDesign.Hint != "")
            {
                _xElement.Add(new XAttribute("hint", ItemDesign.Hint));
            }

            if (ItemDesign.Min != "")
            {
                _xElement.Add(new XAttribute("min", ItemDesign.Min));
            }

            if (ItemDesign.Up != "")
            {
                _xElement.Add(new XAttribute("up", ItemDesign.Up));
            }

            if (ItemDesign.Protect != "")
            {
                _xElement.Add(new XAttribute("protect", ItemDesign.Protect));
            }

            if (ItemDesign.Nskill != -1)
            {
                _xElement.Add(new XAttribute("nskill", ItemDesign.Nskill));
            }

            if (ItemDesign.MaxCount != 0)
            {
                _xElement.Add(new XAttribute("max_count", ItemDesign.MaxCount));
            }

            if (ItemDesign.OD != 0)
            {
                _xElement.Add(new XAttribute("OD", ItemDesign.OD));
            }

            if (ItemDesign.rOD != 0)
            {
                _xElement.Add(new XAttribute("rOD", ItemDesign.rOD));
            }

            if (ItemDesign.Calibre != "")
            {
                _xElement.Add(new XAttribute("calibre", ItemDesign.Calibre));
            }

            if (ItemDesign.BuildIn != "")
            {
                _xElement.Add(new XAttribute("buildIn", ItemDesign.BuildIn));
            }

            if (ItemDesign.Damage != "")
            {
                _xElement.Add(new XAttribute("damage", ItemDesign.Damage));
            }

            if (ItemDesign.Shot != "")
            {
                _xElement.Add(new XAttribute("shot", ItemDesign.Shot));
            }

            if (ItemDesign.Grouping != 0)
            {
                _xElement.Add(new XAttribute("grouping", ItemDesign.Grouping));
            }

            if (ItemDesign.Piercing != 0)
            {
                _xElement.Add(new XAttribute("piercing", ItemDesign.Piercing));
            }

            if (ItemDesign.Range != 0)
            {
                _xElement.Add(new XAttribute("range", ItemDesign.Range));
            }

            if (ItemDesign.Radius != 0)
            {
                _xElement.Add(new XAttribute("radius", ItemDesign.Radius));
            }

            if (ItemDesign.lb != 0)
            {
                _xElement.Add(new XAttribute("lb", ItemDesign.lb));
            }


            //pf

            if (Res != "")
            {
                _xElement.Add(new XAttribute("res", Res));
            }
            else if (Resources != null)
            {
                _xElement.Add(new XAttribute("res", string.Join(',', Resources)));
            }

            if (PriceType != 1)
            {
                _xElement.Add(new XAttribute("PriceType", PriceType));
            }

            if (Dt != 0)
            {
                _xElement.Add(new XAttribute("dt", Dt));
            }

            if (s3 != "")
            {
                _xElement.Add(new XAttribute("s3", s3));
            }


            switch (Section)
            {
                case "0":
                case "1":
                case "2":
                case "3":
                case "4":
                    _xElement.Add(new XAttribute("section", Section));
                    break;
                default:
                    _xElement.Add(new XAttribute("slot", Section));
                    break;
            }

            if (Cost != -1)
                _xElement.Add(new XAttribute("cost", Cost));

            if (ItemDesign.IsCountable())
                _xElement.Add(new XAttribute("count", Count));

            foreach (var item in Items)
            {
                _xElement.Add(item.Value.XElement);
            }
        }
    }
}