namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Unit;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicRequestAllianceUnitsCommand : LogicCommand
    {
        private const int MAX_REQUIRED_UNITS = 100;

        private string m_message = string.Empty;
        private readonly LogicArrayList<LogicDataSlot> m_requiredUnits = new LogicArrayList<LogicDataSlot>();
        private bool m_max;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            // Limit in UTF-8 bytes.
            var globals = (LogicGlobals) LogicDataTables.GetTable(LogicDataType.GLOBAL);
            this.m_message = stream.ReadStringReference(4 * (globals?.GetMaxMessageLength() ?? 128));

            this.m_requiredUnits.Clear();
            for (int i = System.Math.Min(stream.ReadVInt(), LogicRequestAllianceUnitsCommand.MAX_REQUIRED_UNITS); i > 0; i--)
            {
                LogicDataSlot slot = new LogicDataSlot(null, 0);
                slot.Decode(stream);
                this.m_requiredUnits.Add(slot);
            }

            this.m_max = stream.ReadBoolean();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteStringReference(this.m_message);
            encoder.WriteVInt(this.m_requiredUnits.Size());

            for (int i = 0; i < this.m_requiredUnits.Size(); i++)
            {
                this.m_requiredUnits[i].Encode(encoder);
            }

            encoder.WriteBoolean(this.m_max);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.REQUEST_ALLIANCE_UNITS;
        }

        public override void Destruct()
        {
            base.Destruct();
            this.m_message = null;
        }

        public override int Execute(LogicLevel level)
        {
            if (!LogicDataTables.GetGlobals().EnableRequiredTroopRequest() && this.m_requiredUnits.Size() != 0)
            {
                return -2;
            }

            int result = LogicGamePlayUtil.CheckRequiredUnits(level, this.m_requiredUnits, LogicRequestAllianceUnitsCommand.MAX_REQUIRED_UNITS);

            if (result != 0)
            {
                return result;
            }

            LogicBuilding allianceCastle = level.GetGameObjectManagerAt(0).GetAllianceCastle();

            if (allianceCastle != null)
            {
                LogicBunkerComponent bunkerComponent = allianceCastle.GetBunkerComponent();

                if (bunkerComponent != null && bunkerComponent.GetRequestCooldownTime() <= 0)
                {
                    LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

                    if (playerAvatar != null && playerAvatar.IsChatMuted() && !level.GetGameListener().CanSendWarSignupMessage(this.m_message))
                    {
                        return -2;
                    }

                    LogicAvatar homeOwnerAvatar = level.GetHomeOwnerAvatar();

                    homeOwnerAvatar.GetChangeListener().RequestAllianceUnits(allianceCastle.GetUpgradeLevel(),
                                                                             bunkerComponent.GetUsedCapacity(),
                                                                             bunkerComponent.GetMaxCapacity(),
                                                                             homeOwnerAvatar.GetAllianceCastleUsedSpellCapacity(),
                                                                             homeOwnerAvatar.GetAllianceCastleTotalSpellCapacity(),
                                                                             homeOwnerAvatar.GetAllianceCastleUsedSiegeMachineCapacity(),
                                                                             homeOwnerAvatar.GetAllianceCastleTotalSiegeMachineCapacity(),
                                                                             homeOwnerAvatar.GetAllianceUnits(),
                                                                             this.m_message,
                                                                             this.m_requiredUnits,
                                                                             this.m_max);

                    bunkerComponent.StartRequestCooldownTime();
                    level.SetTroopRequestMessage(this.m_message);

                    LogicArrayList<LogicDataSlot> reinforcements = new LogicArrayList<LogicDataSlot>();

                    if (this.m_requiredUnits.Size() != 0)
                    {
                        LogicDataSlot.CopyArray(this.m_requiredUnits, reinforcements);

                        LogicArrayList<LogicUnitSlot> allianceUnits = homeOwnerAvatar.GetAllianceUnits();

                        for (int i = 0; i < allianceUnits.Size(); i++)
                        {
                            if (allianceUnits[i].GetCount() > 0)
                            {
                                LogicDataSlot.AddCount(reinforcements, allianceUnits[i].GetData(), allianceUnits[i].GetCount());
                            }
                        }
                    }

                    level.SetRequiredReinforcements(reinforcements, this.m_max);
                    level.GetActionsTracker().AllianceDonationsRequested();

                    if (level.GetLiveGlobalManager().IsArmyLoadoutsEnabled())
                    {
                        level.ApplyRequiredReinforcementsToActiveLoadout();
                    }

                    return 0;
                }
            }

            return -1;
        }
    }
}
