using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.VisualBasic.CompilerServices;
using Serilog;
using Uranium.Game.Map;
using Uranium.Game.Users;

namespace Uranium.Game.Items
{
    public static class ItemHelper
    {
        public static void Join(User user, long id1, long id2)
        {
            var item1 = user.ItemGet(id1);
            var item2 = user.ItemGet(id2);

            if (item1 == null || item2 == null) return;
            if (item1.ItemDesign != item2.ItemDesign) return;

            item2.Count += item1.Count;
            ItemManager.ItemSave(item2);

            user.ItemRemove(item1);
            
            item1.GenerateXElement();
            item2.GenerateXElement();
        }

        public static void Split(User user, long id, int count)
        {
            var item = user.ItemGet(id);

            if (item == null) return;
            if (count >= item.Count) return;

            Item itemNew = user.ItemCreate(item.ItemDesign, true, false);

            item.Count -= count;
            itemNew.Count = count;
            itemNew.Section = item.Section;

            ItemManager.ItemSave(item);
            ItemManager.ItemSave(itemNew);
            
            item.GenerateXElement();
            itemNew.GenerateXElement();
        }

        public static void TakeOff(User user, long id)
        {
            ToSection(user, id, "0");
        }

        public static void TakeOn(User user, long id, string itemSlot)
        {
            ToSection(user, id, itemSlot);
        }

        public static void ToSection(User user, long id, string itemSlot, double cost = -1)
        {
            itemSlot = ItemChangeSectionCheck(user, id, itemSlot);
            if (itemSlot == "") return;

            var userItem = user.ItemGet(id);

            if (userItem == null) return;

            userItem.Section = itemSlot;
            userItem.Cost = cost;
            
            userItem.GenerateXElement();

            ItemManager.ItemSave(userItem);
        }

        public static string ItemChangeSectionCheck(User user, long id, string itemSlot)
        {
            var userItem = user.ItemGet(id);

            if (userItem == null) return "";

            switch (itemSlot)
            {
                case "0":
                case "1":
                case "2":
                case "3":
                case "4":
                    break;
                default:
                    var a = new List<string>();

                    foreach (var st in userItem.ItemDesign.StList)
                    {
                        foreach (var stSym in st)
                        {
                            var b = stSym.ToString();
                            if (!a.Contains(b))
                            {
                                a.Add(b);
                            }
                        }
                    }

                    if (!userItem.ItemDesign.StList.Any(st => st.Contains(itemSlot))) return "";

                    foreach (Item item in user.ItemsOnUser().Values)
                    {
                        if (item.Section == itemSlot) return "";
                    }

                    foreach (var s in userItem.ItemDesign.StList)
                    {
                        if (!s.Contains(itemSlot)) continue;
                        itemSlot = s;
                        break;
                    }


                    break;
            }

            
            return itemSlot;
        }

        public static void Unload(User user, long id1, long id2)
        {
            var item1 = user.ItemGet(id1);
            var item2 = item1.Items[id2];

            if (item2 == null || item1 == null) return;

            item1.Items.Remove(item2.Id);

            user.ItemAdd(item2);

            ItemManager.ItemInItemRemove(item2);
            
            item1.GenerateXElement();
            item2.GenerateXElement();
        }

        public static void Insert(User user, long id1, long id2)
        {
            var what = user.ItemGet(id1);
            var where = user.ItemGet(id2);

            if (what == null || where == null) return;

            if (what.ItemDesign.TypePrimary == 785)
            {
                if (what.ItemDesign.Calibre != where.ItemDesign.Calibre) return;

                if (what.Count > where.ItemDesign.MaxCount)
                {
                    var newWhat = user.ItemCreate(what.ItemDesign, true, false);

                    what.Count -= where.ItemDesign.MaxCount;
                    newWhat.Count = where.ItemDesign.MaxCount;

                    ItemManager.ItemSave(what);
                    ItemManager.ItemSave(newWhat);

                    what = newWhat;
                }
            }
            else
            {
                return;
            }

            user.ItemRemove(what);

            where.Items.Add(what.Id, what);

            ItemManager.ItemInItemAdd(what, where);
            
            what.GenerateXElement();
            where.GenerateXElement();
        }

        public static void Drop(User user, long id, int count)
        {
            var item = user.ItemGet(id);

            if (item == null) return;

            if (count != 0)
            {
                if (count > item.Count) return;

                item.Count -= count;
                ItemManager.ItemSave(item);
            }
            else
            {
                user.ItemRemove(item);
            }

            throw new NotImplementedException();
        }

        public static void Pickup(User battleUserUser, long pickupActionId, int pickupActionCount)
        {
            throw new NotImplementedException();
        }

        public static bool FromBuildingToUser(Item item, MapBuilding mapBuilding, User user)
        {
            if (mapBuilding.ItemGet(item.Id) == null)
            {
                return false;
            }

            mapBuilding.ItemRemove(item);
            user.ItemAdd(item);

            return true;
        }

        public static bool FromUserToBuilding(Item item, User user, MapBuilding mapBuilding)
        {
            if (user.ItemGet(item.Id) == null)
            {
                return false;
            }

            user.ItemRemove(item);
            mapBuilding.ItemAdd(item);

            return true;
        }
    }
}