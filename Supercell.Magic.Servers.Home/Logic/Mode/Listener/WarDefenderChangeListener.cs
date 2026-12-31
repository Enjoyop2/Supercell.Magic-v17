namespace Supercell.Magic.Servers.Home.Logic.Mode.Listener
{
    using Supercell.Magic.Logic.Command;
    using Supercell.Magic.Logic.Command.Battle;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Message.Alliance.War;
    using Supercell.Magic.Logic.Mode;
    using Supercell.Magic.Logic.Time;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Servers.Core.Helper;
    using Supercell.Magic.Servers.Core.Network.Message.Request;
    using Supercell.Magic.Servers.Core.Util;
    using Supercell.Magic.Servers.Core.War;
    using Supercell.Magic.Servers.Home.Session;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    internal sealed class WarDefenderChangeListener : ServerTimeAvatarChangeListener
    {
        private const int INSERT_TIME = 5;

        private readonly HomeSession m_session;
        private readonly long m_warId;
        private readonly long m_liveReplayId;
        private bool m_requested;
        private volatile bool m_revealed;
        private LogicCommand m_insert;
        private int m_attackTick = -1;
        private bool m_replayOpened;

        public WarDefenderChangeListener(HomeSession session, LogicGameMode mode, long warId, long liveReplayId) : base(mode)
        {
            this.m_warId = warId;
            this.m_liveReplayId = liveReplayId;
            this.m_session = session;
        }

        public void CheckCommands(LogicArrayList<LogicCommand> commands, int tick, int endTick)
        {
            for (int i = 0; i < commands.Size(); i++)
            {
                LogicCommand command = commands[i];
                int type = (int) command.GetCommandType();
                if (type < 7000 || type >= 8000 || command.GetExecuteSubTick() < tick || command.GetExecuteSubTick() >= endTick)
                {
                    commands.Remove(i--);
                    continue;
                }

                if (command is LogicWarRequestAttackDataCommand)
                {
                    if (this.m_requested)
                        commands.Remove(i--);
                    this.m_requested = true;
                }
                else if (command is LogicWarInsertAttackDataCommand)
                {
                    if (!this.m_revealed || this.m_insert != null)
                        commands.Remove(i--);
                    else
                    {
                        // Use the level's saved defenses.
                        LogicWarInsertAttackDataCommand insert = new LogicWarInsertAttackDataCommand();
                        insert.SetExecuteSubTick(command.GetExecuteSubTick());
                        commands[i] = insert;
                        this.m_insert = insert;
                    }
                }
            }
        }

        /// <summary>A ranked attack can start before the hidden defenses are there, but a replay takes no troops before an insert.</summary>
        /// <returns>The empty insert to put in front of the first troops, or null.</returns>
        public LogicCommand OpenReplay(LogicLevel level, LogicArrayList<LogicCommand> commands)
        {
            if (this.m_replayOpened || level.GetWarBuildings() == null || !level.IsReadyForAttack())
                return null;

            int tick = level.GetLogicTime().GetTick();
            for (int i = 0; i < (commands?.Size() ?? 0); i++)
            {
                if (commands[i].GetExecuteSubTick() != tick || commands[i] is LogicWarInsertAttackDataCommand)
                    continue;

                this.m_replayOpened = true;
                LogicCommand insert = new LogicWarInsertAttackDataCommand();
                insert.SetExecuteSubTick(tick);
                level.GetReplay().RecordCommand(insert);
                return insert;
            }

            return null;
        }

        /// <summary>The client inserts the hidden defenses when it gets them. The server does it for an attack that goes on or ends without them.</summary>
        /// <returns>The command to add now, or null.</returns>
        public LogicCommand InsertMissingDefenses(LogicLevel level, bool ends)
        {
            if (level.GetWarBuildings() == null || !level.GetBattleLog().HasDeployedUnitsOrSpells())
                return null;

            int tick = level.GetLogicTime().GetTick();
            if (this.m_attackTick == -1)
                this.m_attackTick = tick;
            if (!ends && tick - this.m_attackTick < LogicTime.GetSecondsInTicks(INSERT_TIME))
                return null;

            if (this.m_insert != null && this.m_insert.GetExecuteSubTick() >= tick)
            {
                // The client wants to do it later.
                this.m_insert.SetExecuteSubTick(tick);
                return null;
            }

            this.m_insert = new LogicWarInsertAttackDataCommand();
            this.m_insert.SetExecuteSubTick(tick);
            return this.m_insert;
        }

        public override void WarAttackDataRequested(LogicJSONArray buildings, LogicJSONArray traps, LogicArrayList<LogicUnitSlot> units)
        {
            var mode = this.m_session.GameMode;
            void Reveal(bool accepted)
            {
                if (!accepted || this.m_session.IsDestructed() || mode != this.m_session.GameMode || this.m_revealed)
                    return;

                this.m_revealed = true;
                AllianceWarAttackVillageHiddenObjectDataMessage hidden = new AllianceWarAttackVillageHiddenObjectDataMessage();
                hidden.SetBuildingList(buildings);
                hidden.SetTrapList(traps);
                hidden.SetUnitList(units);
                this.m_session.SendPiranhaMessage(hidden, 1);
            }

            if (mode.GetLogicGameMode().GetLevel().GetMatchType() is 10 or 15)
            {
                Reveal(true);
                return;
            }
            WarAttackDelivery.Send(new WarAttackUpdateRequestMessage
            {
                Action = WarAttackUpdateRequestMessage.REVEAL, WarId = this.m_warId,
                LiveReplayId = this.m_liveReplayId, Timestamp = TimeUtil.GetTimestamp()
            }, Reveal);
        }
    }
}
