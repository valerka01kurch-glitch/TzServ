using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Timers;
using System.Xml.Linq;
using Serilog;
using Uranium.Game.Battles.BattleActions;
using Uranium.Game.Items;
using Uranium.Game.Users;
using Uranium.Messages;
using Uranium.Messages.Outgoing.GameServer.Battle;
using Uranium.Messages.Outgoing.GameServer.Character;
using Uranium.Net;
using Action = Uranium.Messages.Outgoing.GameServer.Battle.Action;

namespace Uranium.Game.Battles
{
    public class Battle
    {
        public long Id { get; set; }
        public BattleMap BattleMap { get; set; }
        public List<BattleUser> BattleUsers { get; set; } = new List<BattleUser>();
        public int K { get; set; } = 8;
        public int Z { get; set; } = 8;
        public bool coral { get; set; }

        public int Turn { get; set; } = 0;
        public int Time { get; set; } = 0;

        private int MaxTurns { get; set; } = 50;

        private Timer battleTimer;

        private string TurnPackets = "";

        private bool ended = false;

        public Battle()
        {
            BattleStart();
        }

        public void BattleStart()
        {
            battleTimer = new Timer();
            battleTimer.Elapsed += CheckTurn;
            battleTimer.Interval = 1000; // 1000 ms is one second

            StartTurn();

            battleTimer.Start();
        }

        public void BattleEnd()
        {
            battleTimer.Stop();

            //new Bend().AddV(4).AddStop(1);
            foreach (var battleUser in BattleUsers)
            {
                battleUser.user.BattleId = 0;
                battleUser.user.Connection.SendData(new Bend().AddV(BattleEndType.Victory));
            }

            ended = true;
        }

        public void StartTurn()
        {
            Turn++;
            Time = 60;

            foreach (BattleUser battleUser in BattleUsers)
            {
                battleUser.JustEntered = false;
                battleUser.CalculateStats();
            }
        }

        public void EndTurn()
        {
            bool caclucating = true;
            int currentSF = 0;

            while (caclucating)
            {
                int toCalc = 0;

                foreach (BattleUser battleUser in BattleUsers)
                {
                    if (!battleUser.active) continue;

                    CheckUserTurn:
                    if (battleUser.NextSF > currentSF)
                    {
                        toCalc++;
                        continue;
                    }

                    if (battleUser.NextSF != currentSF) continue;

                    if (battleUser.BattleActionIns.Count == 0) continue;

                    BattleAction battleAction = battleUser.BattleActionIns[0];
                    battleUser.BattleActionIns.RemoveAt(0);

                    if (!BattleActionHelper.TryAction(new Action().AddSf(currentSF), battleUser, battleAction, this))
                    {
                        goto CheckUserTurn;
                    }

                    toCalc++;
                }

                currentSF++;

                if (toCalc == 0)
                {
                    caclucating = false;
                }
            }


            var turnPacket = GenerateTurnPacket();
            TurnPackets += turnPacket.ToString();

            foreach (var battleUser in BattleUsers)
            {
                battleUser.BattleActionOuts.Clear();
                battleUser.NextSF = 0;
                battleUser.BattleTurnStage = BattleTurnStage.Thinking;
                battleUser.user.Connection.SendData(turnPacket);
            }

            if (Turn == MaxTurns || BattleUsers.Count(user => user.active) <= 1)
            {
                BattleEnd();
                return;
            }

            StartTurn();
        }

        public void CheckTurn(object source, ElapsedEventArgs e)
        {
            Time--;
            if (Time <= 0 || BattleUsers.All(user => user.BattleTurnStage == BattleTurnStage.Ended))
            {
                EndTurn();
            }
        }

        public Messages.Outgoing.GameServer.Battle.Battle GenerateBattlePacket()
        {
            var battle = new Messages.Outgoing.GameServer.Battle.Battle();
            battle.XElement.Add(new XAttribute("t", Time));
            battle.XElement.Add(new XAttribute("t2", Time));
            battle.XElement.Add(new XAttribute("new_battle", 1));
            battle.XElement.Add(new XAttribute("noChangeClothes", 1));
            battle.XElement.Add(new XAttribute("turn", Turn));
            battle.XElement.Add(new XAttribute("cl", coral ? 1 : 0)); // coral
            battle.XElement.Add(new XAttribute("k", K)); // 8 - noescape
            battle.XElement.Add(new XAttribute("f", BattleMap.F));
            battle.XElement.Add(new XAttribute("z", Z));
            battle.XElement.Add(new XAttribute("planstop", Turn > 1 ? 1:0));
            //xElement.Add(new XAttribute("note", "1,1,"+ DateTimeOffset.Now.ToUnixTimeSeconds()));

            /*
            xElement.Add(new XAttribute("t", K));
            xElement.Add(new XAttribute("t2", K));
            xElement.Add(new XAttribute("rf", K));
            xElement.Add(new XAttribute("ms_d", 1)); //mission_data
            xElement.Add(new XAttribute("planstop", -1)); // no plan before turn

            xElement.Add(new XAttribute("x1", 0));
            xElement.Add(new XAttribute("x2", 47));
            xElement.Add(new XAttribute("y1", 0));
            xElement.Add(new XAttribute("y2", 25));
            xElement.Add(new XAttribute("new_battle", 1));
            */
            var mapXElement = new XElement("MAP");

            mapXElement.Add(new XAttribute("v", BattleMap.V));

            battle.XElement.Add(mapXElement);

            foreach (BattleUser battleUser in BattleUsers)
            {
                XElement _xElement = new XElement("USER");

                if (battleUser.user != null)
                {
                    battleUser.user.FillXElement(_xElement);
                }
                else
                {
                    _xElement.Add(new XAttribute("login", battleUser.Login));
                }

                _xElement.Add(new XAttribute("side", battleUser.Side));
                _xElement.Add(new XAttribute("bx", battleUser.Bx + 8));
                _xElement.Add(new XAttribute("by", battleUser.By));
                _xElement.Add(new XAttribute("direct", battleUser.Direct));
                _xElement.Add(new XAttribute("run", battleUser.Run));
                _xElement.Add(new XAttribute("block", battleUser.Block));

                battle.XElement.Add(_xElement);
            }

            return battle;
        }

        public PacketOut GenerateTurnPacket()
        {
            var turn = new Turn().AddInfo(Turn, Time);

            foreach (BattleUser battleUser in BattleUsers)
            {
                XElement userXElement = new XElement("USER");


                if (battleUser.JustEntered)
                {
                    battleUser.user.FillXElement(userXElement);
                    userXElement.Add(new XAttribute("side", battleUser.Side));
                    userXElement.Add(new XAttribute("bx", battleUser.Bx + 8));
                    userXElement.Add(new XAttribute("by", battleUser.By));
                    userXElement.Add(new XAttribute("direct", battleUser.Direct));
                    userXElement.Add(new XAttribute("run", battleUser.Run));
                    userXElement.Add(new XAttribute("block", battleUser.Block));
                }
                else
                {
                    userXElement.Add(new XAttribute("login", battleUser.Login));
                }

                foreach (Action battleUserBattleActionOut in battleUser.BattleActionOuts)
                {
                    userXElement.Add(battleUserBattleActionOut.XElement);
                }

                turn.XElement.Add(userXElement);
            }

            return turn;
        }

        public bool BattleUserAdd(User user)
        {
            if (ended) return false;
            if (!user.IsOnline) return false;
            if (user.IsInBattle) return false;

            if (BattleUsers.Exists(bu => bu.user == user)) return false;

            BattleUser battleUser = new BattleUser {user = user, Login = user.Login};
            BattleUsers.Add(battleUser);

            Random r = new Random();
            user.BattleId = Id;
            battleUser.Side = 1;
            battleUser.Bx = (short) r.Next(0, BattleMap.X);
            battleUser.By = (short) r.Next(0, BattleMap.Y);
            battleUser.Direct = 4;
            battleUser.Run = 1;
            battleUser.Block = 0;
            battleUser.JustEntered = true;

            if (Turn > 1)
            {
                battleUser.BattleTurnStage = BattleTurnStage.Ended;
            }

            battleUser.CalculateStats();

            SendUserInfo(user);
            SendBattleInfo(user);

            return true;
        }

        public void SendUserInfo(User user)
        {
            user.Connection.SendData(new MyParam().AddBattle(user.BattleUser));
        }

        public void SendBattleInfo(User user)
        {
            var a = GenerateBattlePacket().XElement;

            user.Connection.SendData(a + TurnPackets);
        }

        public BattleUser BattleUserGet(User user)
        {
            return BattleUsers.Find(bu => bu.user == user);
        }

        public BattleUser BattleUserGet(string login)
        {
            return BattleUsers.Find(bu => bu.user.Login == login);
        }
    }
}