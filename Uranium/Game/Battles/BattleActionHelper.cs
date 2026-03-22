using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using Serilog;
using Uranium.Game.Battles.BattleActions;
using Uranium.Game.Items;
using Action = Uranium.Messages.Outgoing.GameServer.Battle.Action;

namespace Uranium.Game.Battles
{
    public static class BattleActionHelper
    {
        public static bool TryAction(Action action, BattleUser battleUser, BattleAction battleAction, Battle battle)
        {
            int requiredOD = 0;
            int requiredSF = 0;

            switch (battleAction.GetType().Name)
            {
                case "TurnAction":
                    if (!Turn(action, battleUser, (TurnAction) battleAction, out requiredOD, out requiredSF))
                    {
                        return false;
                    }

                    break;
                case "GoAction":
                    if (!Go(action, battleUser, (GoAction) battleAction, out requiredOD, out requiredSF))
                    {
                        return false;
                    }

                    break;
                case "RunAction":
                    if (!Run(action, battleUser, (RunAction) battleAction, out requiredOD, out requiredSF))
                    {
                        return false;
                    }

                    break;
                case "NopAction":
                    if (!Nop(action, battleUser, (NopAction) battleAction, out requiredOD, out requiredSF))
                    {
                        return false;
                    }

                    break;
                case "TakeOnAction":
                    if (!TakeOn(action, battleUser, (TakeOnAction) battleAction, out requiredOD,
                        out requiredSF))
                    {
                        return false;
                    }

                    break;
                case "TakeOffAction":
                    if (!TakeOff(action, battleUser, (TakeOffAction) battleAction, out requiredOD,
                        out requiredSF))
                    {
                        return false;
                    }

                    break;
                case "ToSectionAction":
                    if (!ToSection(action, battleUser, (ToSectionAction) battleAction, out requiredOD,
                        out requiredSF))
                    {
                        return false;
                    }

                    break;
                case "SplitAction":
                    if (!Split(action, battleUser, (SplitAction) battleAction, out requiredOD,
                        out requiredSF))
                    {
                        return false;
                    }

                    break;
                case "JoinAction":
                    if (!Join(action, battleUser, (JoinAction) battleAction, out requiredOD,
                        out requiredSF))
                    {
                        return false;
                    }

                    break;
                case "RuporAction":
                    if (!Rupor(action, battleUser, (RuporAction) battleAction, out requiredOD,
                        out requiredSF))
                    {
                        return false;
                    }

                    break;
                case "BlockAction":
                    if (!Block(action, battleUser, (BlockAction) battleAction, out requiredOD,
                        out requiredSF))
                    {
                        return false;
                    }

                    break;
                case "PickupAction":
                    if (!Pickup(action, battleUser, (PickupAction) battleAction, out requiredOD,
                        out requiredSF))
                    {
                        return false;
                    }

                    break;
                case "DropAction":
                    if (!Drop(action, battleUser, (DropAction) battleAction, out requiredOD,
                        out requiredSF))
                    {
                        return false;
                    }

                    break;
                case "PetAction":
                    if (!Pet(action, battleUser, (PetAction) battleAction, out requiredOD,
                        out requiredSF))
                    {
                        return false;
                    }

                    break;
                case "EscAction":
                    if (!Esc(action, battleUser, (EscAction) battleAction, out requiredOD,
                        out requiredSF))
                    {
                        return false;
                    }

                    break;
                case "FireAction":
                    if (!Fire(action, battleUser, (FireAction) battleAction, out requiredOD,
                        out requiredSF, battle))
                    {
                        return false;
                    }

                    break;
                case "GetAllAction":
                    if (!GetAll(action, battleUser, (GetAllAction) battleAction, out requiredOD,
                        out requiredSF))
                    {
                        return false;
                    }

                    break;
                case "UnloadAction":
                    if (!Unload(action, battleUser, (UnloadAction) battleAction, out requiredOD,
                        out requiredSF))
                    {
                        return false;
                    }

                    break;
                case "InsertAction":
                    if (!Insert(action, battleUser, (InsertAction) battleAction, out requiredOD,
                        out requiredSF))
                    {
                        return false;
                    }

                    break;
            }

            battleUser.OD -= requiredOD;
            battleUser.NextSF += requiredSF;


            return requiredSF != 0;
        }

        private static bool Esc(Action action, BattleUser battleUser, EscAction battleAction, out int requiredOD,
            out int requiredSF)
        {
            requiredOD = 0;
            requiredSF = 0;

            if (battleUser.OD < requiredOD)
            {
                return false;
            }

            return true;
        }

        private static bool Pet(Action action, BattleUser battleUser, PetAction battleAction, out int requiredOD,
            out int requiredSF)
        {
            requiredOD = 0;
            requiredSF = 0;

            if (battleUser.OD < requiredOD)
            {
                return false;
            }

            return true;
        }

        private static bool Drop(Action action, BattleUser battleUser, DropAction battleAction, out int requiredOD,
            out int requiredSF)
        {
            requiredOD = 0;
            requiredSF = 0;

            if (battleUser.OD < requiredOD)
            {
                return false;
            }

            ItemHelper.Drop(battleUser.user, battleAction.id, battleAction.count);
            return true;
        }

        private static bool Pickup(Action action, BattleUser battleUser, PickupAction battleAction, out int requiredOD,
            out int requiredSF)
        {
            requiredOD = 0;
            requiredSF = 0;

            if (battleUser.OD < requiredOD)
            {
                return false;
            }

            ItemHelper.Pickup(battleUser.user, battleAction.id, battleAction.count);
            return true;
        }

        private static bool Block(Action action, BattleUser battleUser, BlockAction battleAction, out int requiredOD,
            out int requiredSF)
        {
            requiredOD = 0;
            requiredSF = 0;

            if (battleUser.OD < requiredOD)
            {
                return false;
            }

            return true;
        }

        private static bool Rupor(Action action, BattleUser battleUser, RuporAction battleAction, out int requiredOD,
            out int requiredSF)
        {
            requiredOD = 20;
            requiredSF = 22;

            if (battleUser.OD < requiredOD)
            {
                return false;
            }

            battleUser.BattleActionOutAdd(action
                .UserSay(battleAction.Txt));

            return true;
        }

        private static bool Join(Action action, BattleUser battleUser, JoinAction battleAction, out int requiredOD,
            out int requiredSF)
        {
            requiredOD = 0;
            requiredSF = 0;

            if (battleUser.OD < requiredOD)
            {
                return false;
            }

            ItemHelper.Join(battleUser.user, battleAction.id1, battleAction.id2);

            //TODO показать вещь
            return true;
        }

        private static bool Fire(Action action, BattleUser battleUser, FireAction battleAction, out int requiredOD,
            out int requiredSF, Battle battle)
        {
            requiredOD = 0;
            requiredSF = 0;

            if (battleUser.OD < requiredOD)
            {
                return false;
            }

            int x = battleAction.x;
            int y = battleAction.y;

            if (battleAction.to != "")
            {
                BattleUser target = battle.BattleUserGet(battleAction.to);
                if (target != null)
                {
                    x = target.Bx;
                    y = target.By;
                }
            }

            Item weapon = null;
            if (battleAction.id != -1 && battleAction.id != 0)
            {
                weapon = battleUser.user.ItemsOnUser()[battleAction.id];
            }

            if (x == -1 || y == -1)
            {
                return false;
            }

            Point point = new Point(x, y);

            FireType type = (FireType) battleAction.type;

            DoFire(battleUser, action, battle, weapon, type, point, battleAction.region);

            return true;
        }

        private static void DoFire(BattleUser battleUser, Action action, Battle battle, Item weapon, FireType type,
            Point point, int battleActionRegion)
        {
            //считаем макс. расстояние
            //считаем задетые клетки
            //считаем юзеров на клетках

            List<string> affectedSlots = new List<string>();

            switch (battleActionRegion)
            {
                case 1://foot
                    affectedSlots.Add("A");
                    affectedSlots.Add("B");
                    break;
                case 2://тело
                    affectedSlots.Add("C");
                    affectedSlots.Add("D");
                    affectedSlots.Add("E");
                    affectedSlots.Add("G");
                    affectedSlots.Add("H");
                    break;
                case 3://голова
                    affectedSlots.Add("F");
                    break;
                case 4://корпус
                    affectedSlots.Add("C");
                    break;
                case 5://правая
                    affectedSlots.Add("D");
                    affectedSlots.Add("G");
                    break;
                case 6://левая
                    affectedSlots.Add("E");
                    affectedSlots.Add("H");
                    break;
            }

            Dictionary<Point, double> affectedTiles = new Dictionary<Point, double>(); // клетка - степень урона
            Dictionary<BattleUser, double> affectedUsers = new Dictionary<BattleUser, double>();
            Dictionary<BattleUser, BattleDamage> damagedUsers = new Dictionary<BattleUser, BattleDamage>();
            
            
            affectedTiles.Add(point, 1);

            foreach (KeyValuePair<Point,double> affectedTile in affectedTiles)
            {
                foreach (BattleUser battleBattleUser in battle.BattleUsers)
                {
                    if (battleBattleUser.Bx == affectedTile.Key.X && battleBattleUser.By == affectedTile.Key.Y)
                    {
                        affectedUsers.Add(battleBattleUser, affectedTile.Value);
                    }
                }
            }

            foreach (KeyValuePair<BattleUser,double> affectedUser in affectedUsers)
            {
                double damageKoef = affectedUser.Value;
                int damage = 0;
                
                List<ItemDamage> damages = new List<ItemDamage>();
                List<ItemDamage> protections = new List<ItemDamage>();

                if (weapon == null)
                {
                    damages = new List<ItemDamage>(){new ItemDamage(){type = DamageType.Shock, min = 1, max = 1}};
                }
                else
                {
                    damages = weapon.DamageList;
                }

                foreach (var item in affectedUser.Key.user.ItemsOnUser().Values)
                {
                    if (!affectedSlots.Contains(item.Section)) continue;
                    
                    foreach (ItemDamage protect in item.ProtectList)
                    {
                        ItemDamage existingDamage =
                            protections.FirstOrDefault(i => i.type == protect.type);
                        if (existingDamage != null)
                        {
                            existingDamage.min += protect.min;
                            existingDamage.max += protect.max;
                        }
                        else
                        {
                            protections.Add(new ItemDamage(){type = protect.type, min = protect.min, max = protect.max});
                        }
                    }
                }


                foreach (ItemDamage itemDamage in damages)
                {
                    
                }
                damagedUsers.Add(affectedUser.Key, new BattleDamage() {Damage = damage, Crit = 0});
            }
            
            battleUser.BattleActionOutAdd(action
                .AddFire(type, point, damagedUsers));
        }

        private static bool GetAll(Action action, BattleUser battleUser, GetAllAction battleAction, out int requiredOD,
            out int requiredSF)
        {
            requiredOD = 0;
            requiredSF = 0;

            if (battleUser.OD < requiredOD)
            {
                return false;
            }

            return true;
        }

        private static bool Unload(Action action, BattleUser battleUser, UnloadAction battleAction, out int requiredOD,
            out int requiredSF)
        {
            requiredOD = 0;
            requiredSF = 0;

            if (battleUser.OD < requiredOD)
            {
                return false;
            }

            ItemHelper.Unload(battleUser.user, battleAction.id1, battleAction.id2);
            return true;
        }

        private static bool Insert(Action action, BattleUser battleUser, InsertAction battleAction, out int requiredOD,
            out int requiredSF)
        {
            requiredOD = 0;
            requiredSF = 0;

            if (battleUser.OD < requiredOD)
            {
                return false;
            }

            ItemHelper.Insert(battleUser.user, battleAction.id1, battleAction.id2);
            return true;
        }

        private static bool Split(Action action, BattleUser battleUser, SplitAction battleAction, out int requiredOD,
            out int requiredSF)
        {
            requiredOD = 0;
            requiredSF = 0;

            if (battleUser.OD < requiredOD)
            {
                return false;
            }

            ItemHelper.Split(battleUser.user, battleAction.id, battleAction.count);

            //TODO показать вещь
            return true;
        }

        private static bool ToSection(Action action, BattleUser battleUser, ToSectionAction battleAction,
            out int requiredOD, out int requiredSF)
        {
            requiredOD = 0;
            requiredSF = 0;

            if (ItemHelper.ItemChangeSectionCheck(battleUser.user, battleAction.id,
                    battleAction.section) == "")
            {
                return false;
            }

            if (battleUser.OD < requiredOD)
            {
                return false;
            }

            ItemHelper.ToSection(battleUser.user, battleAction.id, battleAction.section);

            //TODO показать вещь
            return true;
        }

        private static bool TakeOff(Action action, BattleUser battleUser, TakeOffAction battleAction,
            out int requiredOD, out int requiredSF)
        {
            requiredOD = 0;
            requiredSF = 0;

            if (ItemHelper.ItemChangeSectionCheck(battleUser.user, battleAction.id, "0") == "")
            {
                return false;
            }

            var itemTakeOff = battleUser.user.ItemGet(battleAction.id);

            requiredOD = itemTakeOff.ItemDesign.OD;

            if (battleUser.OD < requiredOD)
            {
                return false;
            }

            ItemHelper.TakeOff(battleUser.user, battleAction.id);

            //TODO показать вещь
            return true;
        }

        private static bool TakeOn(Action action, BattleUser battleUser, TakeOnAction battleAction, out int requiredOD,
            out int requiredSF)
        {
            requiredSF = 0;

            var itemTakeOn = battleUser.user.ItemGet(battleAction.id);

            requiredOD = itemTakeOn.ItemDesign.OD;

            if (battleUser.OD < requiredOD)
            {
                return false;
            }

            if (ItemHelper.ItemChangeSectionCheck(battleUser.user, battleAction.id,
                    battleAction.slot) == "")
            {
                return false;
            }

            ItemHelper.TakeOn(battleUser.user, battleAction.id, battleAction.slot);

            //TODO показать вещь

            return true;
        }

        private static bool Nop(Action action, BattleUser battleUser, NopAction battleAction, out int requiredOD,
            out int requiredSF)
        {
            requiredOD = battleAction.OD;
            requiredSF = 0;

            if (battleUser.OD < requiredOD)
            {
                return false;
            }

            return true;
        }

        private static bool Run(Action action, BattleUser battleUser, RunAction battleAction, out int requiredOD,
            out int requiredSF)
        {
            requiredOD = 3;
            requiredSF = 1;

            if (battleUser.OD < requiredOD)
            {
                return false;
            }

            battleUser.Run = battleAction.Type;
            battleUser.BattleActionOutAdd(action
                .SitDown(battleAction.Type));

            return true;
        }

        private static bool Go(Action action, BattleUser battleUser, GoAction battleAction, out int requiredOD,
            out int requiredSF)
        {
            requiredOD = 0;
            requiredSF = 0;

            switch (battleUser.Run)
            {
                case 1:
                    requiredOD = 2;
                    requiredSF = 6;
                    break;
                case 2:
                    requiredOD = 2;
                    requiredSF = 2;
                    break;
                case 3:
                    requiredOD = 2;
                    requiredSF = 6;
                    break;
            }

            if (battleUser.Run == 5)
            {
                return false;
            }

            if (battleUser.OD < requiredOD)
            {
                return false;
            }

            if (battleAction.To != battleUser.Direct)
            {
                battleUser.BattleActionIns.Insert(0, battleAction);
                battleUser.BattleActionIns.Insert(0, new TurnAction {To = battleAction.To, Free = true});
                return false;
            }
            else
            {
                short newX;
                short newY;
                BattleUtils.CaclucateNextGex(battleUser.Bx, battleUser.By, battleUser.Direct, out newX,
                    out newY);

                if (true) //TODO ПРОВЕРИТЬ КЛЕТКУ
                {
                    battleUser.Bx = newX;
                    battleUser.By = newY;

                    battleUser.BattleActionOutAdd(action.GoUserTo());
                }
                else
                {
                    return false;
                }
            }

            return true;
        }

        private static bool Turn(Action action, BattleUser battleUser, TurnAction turnAction,
            out int requiredOD, out int requiredSF)
        {
            requiredOD = 0;
            requiredSF = 3;

            if (!turnAction.Free)
            {
                requiredOD = 1;
            }

            if (battleUser.OD < requiredOD)
            {
                return false;
            }

            battleUser.Direct = turnAction.To;
            battleUser.BattleActionOutAdd(action.DirectUserTo(turnAction.To));

            return true;
        }
    }
}