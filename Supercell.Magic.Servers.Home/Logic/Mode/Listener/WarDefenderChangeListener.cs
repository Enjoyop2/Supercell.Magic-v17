namespace Supercell.Magic.Servers.Home.Logic.Mode.Listener
{
    using Supercell.Magic.Logic.Command;
    using Supercell.Magic.Logic.Command.Battle;
    using Supercell.Magic.Logic.Message.Alliance.War;
    using Supercell.Magic.Logic.Mode;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Servers.Core.Helper;
    using Supercell.Magic.Servers.Core.Network.Message.Request;
    using Supercell.Magic.Servers.Core.Util;
    using Supercell.Magic.Servers.Core.War;
    using Supercell.Magic.Servers.Home.Session;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    /// <summary>7070 reveals the frozen defenses. The client schedules 7080 on receipt (MessageManager::receiveMessage, 0x10064B360).</summary>
    internal sealed class WarDefenderChangeListener : ServerTimeAvatarChangeListener
    {
        private readonly HomeSession m_session;
        private readonly long m_warId;
        private readonly long m_liveReplayId;
        private bool m_requested;
        private volatile bool m_revealed;
        private bool m_inserted;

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
                    if (!this.m_revealed || this.m_inserted)
                        commands.Remove(i--);
                    else
                    {
                        // Discard the client body. Execute takes the arrays from our own LogicLevel.
                        LogicWarInsertAttackDataCommand insert = new LogicWarInsertAttackDataCommand();
                        insert.SetExecuteSubTick(command.GetExecuteSubTick());
                        commands[i] = insert;
                        this.m_inserted = true;
                    }
                }
            }
        }

        public override void Slot616(LogicJSONArray buildings, LogicJSONArray traps, LogicArrayList<LogicUnitSlot> units)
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

            // Game has already reserved both daily slots for a Legend attack.
            if (mode.GetLogicGameMode().GetLevel().GetMatchType() == 10)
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
