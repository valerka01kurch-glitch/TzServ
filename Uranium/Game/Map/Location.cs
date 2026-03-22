using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Xml.Linq;
using MySql.Data.MySqlClient;
using TimeZero1.Game.Map;
using Uranium.Game.Battles.BattleActions;
using Uranium.Game.Enum;

namespace Uranium.Game.Map
{
    public class Location
    {
        public Location()
        {
        }

        public short X { get; set; }
        public short Y { get; set; }
        public char T { get; set; }
        public string namez { get; set; }
        public string flags { get; set; }
        public int o { get; set; }
        public int z { get; set; }
        public int danger { get; set; }
        public int tm { get; set; }
        public int n { get; set; }
        public int timez { get; set; }
        public bool b { get; set; }
        //public char m { get; set; }
        public ICollection<MapBuilding> MapBuildings { get; set; } = new List<MapBuilding>();
        public ICollection<MapUser> MapUsers { get; set; } = new List<MapUser>();
        public ICollection<MapObject> MapObjects { get; set; } = new List<MapObject>();
        public bool noUndress { get; set; } = false;


        private XElement _xElement = null;

        public XElement GetXElement()
        {
            if (_xElement != null) return _xElement;

            var m = new StringBuilder("*");
            foreach (var mapObject in MapObjects)
            {
                m.Append(mapObject.Lib);
                m.Append((char)(mapObject.Name + 65));
                m.Append((char)(mapObject.X + 65 + 400));
                m.Append((char)(mapObject.Y + 65 + 400));
                m.Append((char)(mapObject.Layer + 65));
            }

            _xElement = new XElement("L",
                new XAttribute("X", MapUtils.NormalizeLoc(X)),
                new XAttribute("Y", MapUtils.NormalizeLoc(Y)),
                new XAttribute("timez", DateTimeOffset.UtcNow.ToUnixTimeSeconds() + timez),
                new XAttribute("t", T),
                new XAttribute("m", m.ToString()),
                new XAttribute("flags", flags),
                new XAttribute("n", n),
                new XAttribute("b", b ? 1 : 0),
                new XAttribute("o", o),
                new XAttribute("z", z),
                new XAttribute("danger", danger),
                new XAttribute("namez", namez)
            );

            foreach (var building in MapBuildings)
                _xElement.Add(new XElement("B",
                    new XAttribute("X", building.Xpos),
                    new XAttribute("Y", building.Ypos),
                    new XAttribute("Z", building.Z),
                    new XAttribute("name", (int) building.Name),
                    new XAttribute("txt", building.Txt),
                    new XAttribute("N", 0),
                    new XAttribute("layer", building.Layer),
                    new XAttribute("m", m.ToString()),
                    new XAttribute("func", building.Func)));

            foreach (var mapUser in MapUsers)
                _xElement.Add(new XElement("U",
                    new XAttribute("X", mapUser.posX),
                    new XAttribute("Y", mapUser.posY),
                    new XAttribute("Z", mapUser.Z),
                    new XAttribute("layer", mapUser.Layer),
                    new XAttribute("N", mapUser.N),
                    new XAttribute("txt", mapUser.Text),
                    new XAttribute("m", m.ToString()),
                    new XAttribute("func", mapUser.Func)));
                    //new XAttribute("m", mapUser.m)));

            return _xElement;
        }

        public MapBuilding BuildingGet(short id)
        {
            if (id == 0) return null;
            return MapBuildings.FirstOrDefault(b => b.Z == id);
        }
    }
}