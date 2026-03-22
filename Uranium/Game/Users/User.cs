using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using MySql.Data.MySqlClient;
using Serilog;
using Uranium.Game.Battles;
using Uranium.Game.Chat;
using Uranium.Game.Enum;
using Uranium.Game.Items;
using Uranium.Game.Map;
using Uranium.Messages.Outgoing.GameServer;
using Uranium.Messages.Outgoing.GameServer.Building;
using Uranium.Messages.Outgoing.GameServer.Character;
using Uranium.Messages.Outgoing.GameServer.Character.Item;
using Uranium.Messages.Outgoing.GameServer.Character.Money;
using Uranium.Net;
using Battle = Uranium.Game.Battles.Battle;

namespace Uranium.Game.Users
{
    public class User
    {
        public Connection ChatConnection;
        public ChatRoom ChatRoom;
        public Connection Connection;

        public string SessionId;

        public User()
        {
        }

        public User(MySqlDataReader reader)
        {
            Id = reader.GetInt32("Id");
            Login = reader.GetString("Login");
            Email = reader.GetString("Email");
            Password = reader.GetString("Password");
            Man = reader.GetByte("Man");
            Pro = reader.GetInt16("Pro");
            UniQuest = reader.GetInt16("UniQuest");
            ProPwr = reader.GetInt16("ProPwr");
            God = reader.GetBoolean("God");
            Siluet = reader.GetString("Siluet");
            Exp = reader.GetInt32("Exp");
            PvpPoints = reader.GetInt16("PvpPoints");
            PvePoints = reader.GetInt16("PvePoints");
            ForumPoints = reader.GetInt16("ForumPoints");
            Fls = reader.GetInt32("Fls");
            Gametips = reader.GetString("Gametips");
            Gameflags = reader.GetString("Gameflags");
            ChatColor = reader.GetInt16("ChatColor");
            Vip = reader.GetBoolean("Vip");
            About = reader.GetString("About");
            Name = reader.GetString("Name");
            City = reader.GetString("City");
            Dismiss = reader.GetString("Dismiss");
            List = reader.GetString("List");
            Plist = reader.GetString("Plist");
            Note = reader.GetString("Note");
            Bday = reader.GetString("Bday");
            Regday = reader.GetString("Regday");
            Hint = reader.GetInt32("Hint");
            NoDuel = reader.GetBoolean("NoDuel");
            AccFlags = reader.GetInt16("AccFlags");
            Copper = reader.GetDouble("Copper");
            Silver = reader.GetDouble("Silver");
            Gold = reader.GetDouble("Gold");
            P78money = reader.GetDouble("P78money");
            Marks = reader.GetDouble("Marks");
            CasinoCopper = reader.GetDouble("CasinoCopper");
            CasinoSilver = reader.GetDouble("CasinoSilver");
            War = reader.GetDouble("War");
            Npc = reader.GetBoolean("Npc");

            HP = reader.GetInt16("HP");
            Psy = reader.GetInt16("Psy");
            Bio = reader.GetInt16("Bio");
            Stamina = reader.GetInt16("Stamina");

            X = reader.GetInt16("X");
            Y = reader.GetInt16("Y");
            Z = reader.GetInt16("Z");
            Room = reader.GetInt16("Room");

            LastLogin = reader.GetInt64("LastLogin");
            LocTime = reader.GetInt64("LocTime");

            ItemId1 = reader.GetInt64("ItemId1");
            ItemId2 = reader.GetInt64("ItemId2");
            ItemNext = reader.GetInt16("ItemNext");

            BattleId = 0;

            for (var i = 0; i < Skills.Length; i++)
                Skills[i] = reader.GetInt16("Skill" + i);

            for (var i = 0; i < Rep.Length; i++)
            {
                if (i == 10 || i == 11 || i == 12) continue;
                Rep[i] = reader.GetInt16("Rep" + i);
            }

            Fside = reader.GetInt16("Fside");
            Background = reader.GetString("Background");
            SlotLeft = reader.GetInt16("SlotLeft");
            SlotRight = reader.GetInt16("SlotRight");
            SlotFoot = reader.GetInt16("SlotFoot");
            SlotHead = reader.GetInt16("SlotHead");

            using (var mySqlCommand = Database.DatabaseManager.GetMySqlCommand())
            {
                mySqlCommand.CommandText =
                    "SELECT items.* FROM items_users JOIN items ON items.Id = items_users.Id WHERE items_users.UserId = @userId";
                mySqlCommand.Parameters.AddWithValue("@userId", Id);
                Database.DatabaseManager.PrepareMySqlCommand(mySqlCommand);

                using (reader = mySqlCommand.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Item item = ItemManager.ItemCreateFromDb(reader);

                        ItemAdd(item, false);
                    }
                }
            }

            using (var mySqlCommand = Database.DatabaseManager.GetMySqlCommand())
            {
                mySqlCommand.CommandText =
                    "SELECT items.*, items_items.Id2 FROM items, items_items, items_users WHERE items_items.Id2 = items_users.Id AND items.Id = items_items.Id AND items_users.UserId = @userId";
                mySqlCommand.Parameters.AddWithValue("@userId", Id);
                Database.DatabaseManager.PrepareMySqlCommand(mySqlCommand);

                using (reader = mySqlCommand.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Item item = ItemManager.ItemCreateFromDb(reader);

                        Item item2 = ItemGet(reader.GetInt64("Id2"));

                        item2?.Items.Add(item.Id, item);
                    }
                }
            }

            if (ItemId1 == 0)
            {
                ItemId1 = ItemManager.GetItemGeneratorId();
                UpdateInDb("ItemId1", ItemId1);
            }

            if (ItemId2 == 0)
            {
                ItemId2 = ItemManager.GetItemGeneratorId();
                UpdateInDb("ItemId2", ItemId2);
            }
        }

        public Battle Battle => IsInBattle ? BattleManager.BattleGet(BattleId) : null;
        public bool IsInBattle => BattleId != 0;
        public bool IsOnline => Connection != null;

        public int Id { get; set; }
        public string Login { get; set; } = "";
        public string Email { get; set; } = "";
        public string Password { get; set; } = "";
        public short Man { get; set; } = (short) ManEnum.Man;
        public short Pro { get; set; } = (short) ProfessionEnum.None;
        public short UniQuest { get; set; } = (short) ProfessionEnum.None;
        public short ProPwr { get; set; }
        public bool God { get; set; }
        public bool Npc { get; set; }

        private long ItemId1 { get; set; }
        private long ItemId2 { get; set; }
        private short ItemNext { get; set; }

        public string Siluet { get; set; } = string.Join(",",
            "type=1",
            "body=5",
            "body2=1",
            "head=3",
            "hair=21",
            "rgb=40",
            "hair_rgb=21");

        public int Level => UserLevelHelper.GetLevelByPoints(Exp);
        public int Exp { get; set; } = 1;
        public short PvpPoints { get; set; }
        public short PvePoints { get; set; }
        public short ForumPoints { get; set; }
        public int Fls { get; set; }
        public string Gametips { get; set; } = "";
        public string Gameflags { get; set; } = "";
        public short ChatColor { get; set; } = (short) ChatColorEnum.Black;
        public bool Vip { get; set; }
        public string About { get; set; } = "";
        public string Name { get; set; } = "";
        public string City { get; set; } = "";
        public string Dismiss { get; set; } = "";
        public string List { get; set; } = "";
        public string Plist { get; set; } = "";
        public string Note { get; set; } = "";
        public string Bday { get; set; } = "";
        public string Regday { get; set; } = "";
        public int Hint { get; set; }
        public bool NoDuel { get; set; } = true;
        public short AccFlags { get; set; }
        public double Copper { get; set; }
        public double Silver { get; set; }
        public double Gold { get; set; }
        public double Marks { get; set; }
        public double P78money { get; set; }
        public double War { get; set; }
        public double CasinoCopper { get; set; }
        public double CasinoSilver { get; set; }

        public short Str => UserStatsHelper.GetUserStr(this);
        public short Dex => UserStatsHelper.GetUserDex(this);
        public short Int => UserStatsHelper.GetUserInt(this);
        public short Pow => UserStatsHelper.GetUserPow(this);
        public short Acc => UserStatsHelper.GetUserAcc(this);
        public short Intel => UserStatsHelper.GetUserIntel(this);

        public short HP { get; set; }
        public short Psy { get; set; }
        public short Bio { get; set; }
        public short Stamina { get; set; }

        public short MaxHP => UserStatsHelper.GetUserMaxHP(this);
        public short MaxPsy => UserStatsHelper.GetUserMaxPsy(this);
        public short MaxBio => UserStatsHelper.GetUserMaxBio(this);

        public short ODratio => 1;

        public short Group { get; set; }

        public short X { get; set; }
        public short Y { get; set; }
        public short Z { get; set; }
        public short Room { get; set; }
        public long BattleId { get; set; }

        public long LastLogin { get; set; }
        public long LocTime { get; set; }

        public string Img = "";
        public short Fside { get; set; }
        public string Background { get; set; }

        public short SlotLeft { get; set; }
        public short SlotRight { get; set; }
        public short SlotFoot { get; set; }
        public short SlotHead { get; set; }

        public short[] Skills { get; set; } = new short[20];
        public short[] Rep { get; set; } = new short[14];

        public short EmptyPerk { get; set; }

        public Dictionary<long, Perk> Perks { get; set; } = new Dictionary<long, Perk>();

        private Dictionary<long, Item> Items { get; set; } = new Dictionary<long, Item>();

        public Location Location => MapManager.LocationGet(X, Y);

        public MapBuilding MapBuilding => Z != 0 ? Location.BuildingGet(Z) : null;

        public Dictionary<long, Item> ItemsOnUser() => new Dictionary<long, Item>(Items.Where(item => (item.Value.Section != "0" && item.Value.Section != "1")));

        public BattleUser BattleUser => IsInBattle ? Battle.BattleUserGet(this) : null;

        public void MoveUser(Location location, bool teleport = false)
        {
            X = location.X;
            Y = location.Y;
            Z = 0;
            Room = 0;
                      
            Connection.User.UpdateInDb(new Dictionary<string, object>
            {
                {
                    "X", X
                },
                {
                    "Y", Y
                },
                {
                    "Z", Z
                },
                {
                    "Room", Room
                }
            });

            if (teleport)
            {
                Connection.SendData(new Portal().AddCoords(this));
            }
            
            ChatRoom?.RemoveFromChatRoom(this);
            ChatManager.GetChatRoom(this).AddToChatRoom(this);
        }

        public void MoveUser(MapBuilding mapBuilding, short room = 0, bool teleport = false)
        {
            X = mapBuilding.X;
            Y = mapBuilding.Y;
            Z = mapBuilding.Z;
            Room = room;
            Connection.User.UpdateInDb(new Dictionary<string, object>
            {
                {
                    "X", X
                },
                {
                    "Y", Y
                },
                {
                    "Z", Z
                },
                {
                    "Room", Room
                }
            });

            if (teleport)
            {
                Connection.SendData(new Portal().AddCoords(this));
            }

            ChatRoom?.RemoveFromChatRoom(this);
            ChatManager.GetChatRoom(this).AddToChatRoom(this);
        }

        public void MoveUser(short room, bool teleport = false)
        {
            Room = room;
            Connection.User.UpdateInDb(new Dictionary<string, object>
            {
                {
                    "Room", Room
                }
            });

            if (teleport)
            {
                Connection.SendData(new Portal().AddCoords(this));
            }
            
            ChatRoom?.RemoveFromChatRoom(this);
            ChatManager.GetChatRoom(this).AddToChatRoom(this);
        }

        public void UpdateInDb(string key, object value)
        {
            UpdateInDb(new Dictionary<string, object>
            {
                {
                    key, value
                }
            });
        }

        public void UpdateInDb(Dictionary<string, object> updates)
        {
            using (var mySqlCommand = Database.DatabaseManager.GetMySqlCommand())
            {
                mySqlCommand.CommandText = "UPDATE users SET " +
                                           string.Join(", ",
                                               updates.Select(update => $"{update.Key} = @{update.Key}")) +
                                           " WHERE Id = @Id";
                mySqlCommand.Parameters.AddWithValue("@Id", Id);
                foreach (var update in updates)
                    mySqlCommand.Parameters.AddWithValue("@" + update.Key, update.Value);
                Database.DatabaseManager.PrepareMySqlCommand(mySqlCommand);
                mySqlCommand.ExecuteNonQuery();
            }
        }

        public void Shutdown()
        {
            using (var mySqlCommand = Database.DatabaseManager.GetMySqlCommand())
            {
                mySqlCommand.CommandText = "UPDATE users SET lastlogin = @lastlogin WHERE id = @Id";
                mySqlCommand.Parameters.AddWithValue("@Id", Id);
                mySqlCommand.Parameters.AddWithValue("@lastlogin", DateTimeOffset.Now.ToUnixTimeSeconds());
                Database.DatabaseManager.PrepareMySqlCommand(mySqlCommand);
                mySqlCommand.ExecuteNonQuery();
            }

            ChatRoom?.RemoveFromChatRoom(this);
            Connection.User = null;
            ChatConnection.User = null;
            Connection.Shutdown();
            ChatConnection.Shutdown();
        }

        public long ItemGenerateNewId()
        {
            var a = new Dictionary<string, object>();
            var newId = ItemId1 + ItemNext;
            ItemNext++;
            if (ItemNext >= 100)
            {
                ItemId1 = ItemId2;
                ItemNext = 0;
                ItemId2 = ItemManager.GetItemGeneratorId();
                Connection.SendData(new Id2().AddId(ItemId2));
                a.Add("ItemId1", ItemId1);
                a.Add("ItemId2", ItemId2);
            }

            a.Add("ItemNext", ItemNext);
            Connection.User.UpdateInDb(a);
            return newId;
        }

        public Item ItemCreate(ItemDesign itemDesign, bool add, bool message, int count = 1)
        {
            Item item = new Item
            {
                Id = ItemGenerateNewId(),
                ItemDesign = itemDesign,
                Section = "0",
                Quality = itemDesign.MaxQuality,
                Count = count
            };

            ItemManager.ItemCreateInDb(item);

            if (add)
            {
                ItemAdd(item, true, message);
            }

            return item;
        }

        public void ItemAdd(Item item, bool addInDb = true, bool message = false)
        {
            Items.Add(item.Id, item);

            if (addInDb)
            {
                using (var mySqlCommand = Database.DatabaseManager.GetMySqlCommand())
                {
                    mySqlCommand.CommandText = "INSERT INTO items_users(UserId, Id) VALUES (@UserId, @Id)";

                    mySqlCommand.Parameters.AddWithValue("@UserId", Id);
                    mySqlCommand.Parameters.AddWithValue("@Id", item.Id);

                    Database.DatabaseManager.PrepareMySqlCommand(mySqlCommand);
                    mySqlCommand.ExecuteNonQuery();
                }
            }

            if (message)
                Connection.SendData(new AddOne().AddItem(item));
        }

        public void ItemRemove(Item item)
        {
            using (var mySqlCommand = Database.DatabaseManager.GetMySqlCommand())
            {
                mySqlCommand.CommandText = "DELETE FROM items_users WHERE Id = @Id";
                mySqlCommand.Parameters.AddWithValue("@Id", item.Id);

                Database.DatabaseManager.PrepareMySqlCommand(mySqlCommand);
                mySqlCommand.ExecuteNonQuery();
            }

            Items.Remove(item.Id);
        }

        public Item ItemGet(long id)
        {
            return Items[id];
        }

        public void SendInBattle(Battle battle)
        {
            BattleId = battle.Id;
            Connection.User.Battle.SendBattleInfo(this);
        }

        public void FillXElement(XElement xElement, bool full = false)
        {
            xElement.Add(new XAttribute("login", Login));
            xElement.Add(new XAttribute("man", (int) Man));
            xElement.Add(new XAttribute("npc", Npc ? 1 : 0));
            xElement.Add(new XAttribute("siluet", Siluet));
            xElement.Add(new XAttribute("level", Level));
            xElement.Add(new XAttribute("X", X));
            xElement.Add(new XAttribute("Y", Y));
            xElement.Add(new XAttribute("Z", Z));
            xElement.Add(new XAttribute("b", Location.b ? 1 : 0));
            xElement.Add(new XAttribute("serverid", 1));
            if (MapBuilding != null)
            {
                xElement.Add(new XAttribute("hztxt", MapBuilding.Txt));
                xElement.Add(new XAttribute("hz", (int) MapBuilding.Type));
                xElement.Add(new XAttribute("ROOM", Room));
                xElement.Add(new XAttribute("owner",
                    CheckBuildMaster(MapBuilding.X, MapBuilding.Y, MapBuilding.Z) ? 1 : 0));
            }

            xElement.Add(new XAttribute("about", About));
            xElement.Add(new XAttribute("name", Name));
            xElement.Add(new XAttribute("city", City));
            xElement.Add(new XAttribute("dismiss", Dismiss));
            xElement.Add(new XAttribute("pro", Pro));
            xElement.Add(new XAttribute("uniquest", UniQuest));
            xElement.Add(new XAttribute("propwr", ProPwr));
            xElement.Add(new XAttribute("maxpropwr", 1));
            xElement.Add(new XAttribute("clan", Clan));
            xElement.Add(new XAttribute("citizen", Citizen));
            xElement.Add(new XAttribute("noduel", NoDuel ? 1 : 0));
            xElement.Add(new XAttribute("rank_points", PvpPoints));
            xElement.Add(new XAttribute("pve_points", PvePoints));
            xElement.Add(new XAttribute("forum_points", ForumPoints));
            xElement.Add(new XAttribute("str", Str));
            xElement.Add(new XAttribute("dex", Dex));
            xElement.Add(new XAttribute("int", Int));
            xElement.Add(new XAttribute("pow", Pow));
            xElement.Add(new XAttribute("acc", Acc));
            xElement.Add(new XAttribute("intel", Intel));
            xElement.Add(new XAttribute("HP", HP));
            xElement.Add(new XAttribute("psy", Psy));
            xElement.Add(new XAttribute("bio", Bio));
            xElement.Add(new XAttribute("stamina", Stamina));
            xElement.Add(new XAttribute("maxHP", MaxHP));
            xElement.Add(new XAttribute("maxPsy", MaxPsy));
            xElement.Add(new XAttribute("maxBio", MaxBio));
            xElement.Add(new XAttribute("ODratio", ODratio));
            xElement.Add(new XAttribute("img", Img));
            xElement.Add(new XAttribute("regday", Regday));
            var frank = new List<string>();
            for (int i = 0; i < Rep.Length; i++)
            {
                if (Rep[i] > 0)
                {
                    frank.Add(i + ":" + UserFracHelper.GetLevelByPoints(Rep[i]));
                }
            }

            xElement.Add(new XAttribute("frank", string.Join(",", frank)));
            xElement.Add(new XAttribute("rep", string.Join(":", Rep)));
            xElement.Add(new XAttribute("fside", Fside));
            xElement.Add(new XAttribute("battleid", BattleId));
            xElement.Add(new XAttribute("bkgrnd", Background));
            //xElement.Add(new XAttribute("brokenslots", "ABCDEFGH"));

            xElement.Add(new XAttribute("sp_left", SlotLeft));
            xElement.Add(new XAttribute("sp_right", SlotRight));
            xElement.Add(new XAttribute("sp_foot", SlotFoot));
            xElement.Add(new XAttribute("sp_head", SlotHead));
            xElement.Add(new XAttribute("trope", "1:2;3:4"));
            xElement.Add(new XAttribute("medals", "1\t2\t3"));
            xElement.Add(new XAttribute("boxMass", "10"));
            xElement.Add(new XAttribute("tcds", ""));
            xElement.Add(new XAttribute("bafs", "42:6240616575:1;"));
            xElement.Add(new XAttribute("bafs_add", ""));
            xElement.Add(new XAttribute("s1", "qwe"));
            xElement.Add(new XAttribute("s2", "asd"));
            xElement.Add(new XAttribute("s3", "JKLGNOMEIUP6QVRTCfFHSDABhWXYcpZqab0re"));


            if (full)
            {
                xElement.Add(new XAttribute("time", DateTimeOffset.Now.ToUnixTimeSeconds()));
                xElement.Add(new XAttribute("tdt", 2));
                xElement.Add(new XAttribute("ses2", SessionId));
                xElement.Add(new XAttribute("id1", ItemId1));
                xElement.Add(new XAttribute("id2", ItemId2));
                xElement.Add(new XAttribute("i1", ItemNext));
                xElement.Add(new XAttribute("god", God ? 1 : 0));
                xElement.Add(new XAttribute("fls", Fls));
                xElement.Add(new XAttribute("gametips", Gametips));
                xElement.Add(new XAttribute("gameflags", Gameflags));
                xElement.Add(new XAttribute("plist", Plist));
                xElement.Add(new XAttribute("note", Note));
                xElement.Add(new XAttribute("hint", Hint));
                xElement.Add(new XAttribute("bdayseted", Bday != string.Empty ? 1 : 0));
                xElement.Add(new XAttribute("acc_flags", AccFlags));
                xElement.Add(new XAttribute("vip", Vip));
                xElement.Add(new XAttribute("cup_0", Copper));
                xElement.Add(new XAttribute("cup_1", Silver));
                xElement.Add(new XAttribute("cup_2", Gold));
                xElement.Add(new XAttribute("silv", Silver));
                xElement.Add(new XAttribute("gold", Gold));
                xElement.Add(new XAttribute("marks", Marks));
                xElement.Add(new XAttribute("p78money", P78money));
                xElement.Add(new XAttribute("war", War));
                xElement.Add(new XAttribute("casino", CasinoCopper + "," + CasinoSilver));
                xElement.Add(new XAttribute("exp", Exp));
                xElement.Add(new XAttribute("empty_up", 10));
                xElement.Add(new XAttribute("empty_perk", 10));
                xElement.Add(new XAttribute("predlevel", UserLevelHelper.GetPrevLevelExp(Exp)));
                xElement.Add(new XAttribute("nextlevel", UserLevelHelper.GetNextLevelExp(Exp)));
                xElement.Add(new XAttribute("loc_time", LocTime));
                xElement.Add(new XAttribute("noUndress", Location.noUndress));
                foreach (var userItem in Items.Values)
                    xElement.Add(userItem.XElement);
            }
            else
            {
                foreach (var userItem in ItemsOnUser().Values)
                    xElement.Add(userItem.XElement);
            }
        }

        public bool CashEdit(double amount, int money = 1)
        {
            switch (money)
            {
                case 1:
                    if (amount < 0 && Copper < amount) return false;
                    Copper += amount;
                    UpdateInDb("Copper", Copper);
                    break;
                case 2:
                    if (amount < 0 && Silver < amount) return false;
                    Silver += amount;
                    UpdateInDb("Silver", Silver);
                    break;
                case 3:
                    if (amount < 0 && Gold < amount) return false;
                    Gold += amount;
                    UpdateInDb("Gold", Gold);
                    break;
                case 4:
                    if (amount < 0 && CasinoCopper < amount) return false;
                    CasinoCopper += amount;
                    UpdateInDb("CasinoCopper", CasinoCopper);
                    break;
                case 5:
                    if (amount < 0 && CasinoSilver < amount) return false;
                    CasinoSilver += amount;
                    UpdateInDb("CasinoSilver", CasinoSilver);
                    break;
                case 6:
                    if (amount < 0 && P78money < amount) return false;
                    P78money += amount;
                    UpdateInDb("P78money", P78money);
                    break;
                case 7:
                    if (amount < 0 && Marks < amount) return false;
                    Marks += amount;
                    UpdateInDb("Marks", Marks);
                    break;
                case 8:
                    if (amount < 0 && War < amount) return false;
                    War += amount;
                    UpdateInDb("War", War);
                    break;
            }

            if (amount < 0)
            {
                Connection.SendData(new DecMoney().AddC(amount, money));
            }
            else
            {
                switch (money)
                {
                    case 1:
                        Connection.SendData(new AddOne().AddItem(new Item()
                        {
                            ItemDesign = ItemManager.ItemDesignGet(1181),
                            Cost = amount
                        })); //, Count = amount}));
                        break;
                    case 2:
                        Connection.SendData(new AddOne().AddItem(new Item()
                        {
                            ItemDesign = ItemManager.ItemDesignGet(1182),
                            Cost = amount
                        })); //, Count = amount}, amount));
                        break;
                    case 3:
                        Connection.SendData(new AddOne().AddItem(new Item()
                        {
                            ItemDesign = ItemManager.ItemDesignGet(1183),
                            Cost = amount
                        })); //, Count = amount}, amount));
                        break;
                    case 6:
                        Connection.SendData(new AddOne().AddItem(new Item()
                        {
                            ItemDesign = ItemManager.ItemDesignGet(1184),
                            Cost = amount
                        })); //, Count = amount}, amount));
                        break;
                }
            }

            return true;
        }


        public string Citizen
        {
            get
            {
                foreach (var item in Items.Values)
                {
                    if (item.ItemDesign.TypePrimary == 778)
                    {
                        return item.Res;
                    }
                }

                return "";
            }
        }

        public string Clan
        {
            get
            {
                foreach (var item in Items.Values)
                {
                    if (item.ItemDesign.TypePrimary == 779)
                    {
                        return item.Made;
                    }
                }

                return "";
            }
        }

        public Item findCitizen(string city)
        {
            foreach (var item in Items.Values)
            {
                if (item.ItemDesign.TypePrimary == 778 && item.Res == city)
                {
                    return item;
                }
            }

            return null;
        }

        public long iamCitizen(string city)
        {
            var a = findCitizen(city);
            return a?.Dt ?? 0;
        }


        public bool FindLicenceMercenary()
        {
            if (God)
            {
                return true;
            }

            foreach (var item in Items.Values)
            {
                if (item.ItemDesign.TypePrimary == 781 && item.ItemDesign.lb == 1)
                {
                    return true;
                }
            }

            return FindCertificate().Contains("N");
        }

        public Item FindCertificateRaw()
        {
            foreach (var item in Items.Values)
            {
                if (item.ItemDesign.TypePrimary == 779)
                {
                    return item;
                }
            }

            return null;
        }

        public string FindCertificate()
        {
            var a = FindCertificateRaw();
            return a?.s3 ?? "";
        }

        public bool CheckBuildMaster(int X, int Y, int Z)
        {
            var keyMade = "$key_" + X + "_" + Y + "_" + Z;

            foreach (var item in Items.Values)
            {
                if (item.ItemDesign.TypePrimary == 782 && (item.Made == keyMade || item.Made == "$key_all"))
                {
                    if (item.Dt == 0 || (item.Dt - DateTimeOffset.UtcNow.ToUnixTimeSeconds() > 0))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        public int Massa => Items.Values.Sum(Item => Item.Massa);
    }
}