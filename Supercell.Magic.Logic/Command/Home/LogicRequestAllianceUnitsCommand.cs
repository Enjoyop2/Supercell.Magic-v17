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
        private string m_message;
        private readonly LogicArrayList<LogicDataSlot> m_requiredUnits = new LogicArrayList<LogicDataSlot>();
        private bool m_max;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_message = stream.ReadStringReference(900000);

            for (int i = stream.ReadVInt(); i > 0; i--)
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
            // v17.360.13 LogicRequestAllianceUnitsCommand::execute
            if (!LogicDataTables.GetGlobals().EnableRequiredTroopRequest() && this.m_requiredUnits.Size() != 0)
            {
                return -2;
            }

            int result = this.CheckRequiredUnits(level);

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

                    // The requested units and those already in the castle, or nothing when any unit will do.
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

        private int CheckRequiredUnits(LogicLevel level)
        {
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            int troopSpace = 0;
            int spellSpace = 0;
            int siegeSpace = 0;

            for (int i = 0; i < this.m_requiredUnits.Size(); i++)
            {
                LogicCombatItemData data = this.m_requiredUnits[i].GetData() as LogicCombatItemData;
                int count = this.m_requiredUnits[i].GetCount();

                if (data == null)
                {
                    return -3;
                }

                if (!data.CanBeDonated())
                {
                    return -4;
                }

                if (count < 0 || count > playerAvatar.GetAllianceCastleTotalCapacity())
                {
                    return -6;
                }

                if (data.DisallowDonation(0, playerAvatar.GetAllianceCastleLevel()))
                {
                    return -7;
                }

                switch (data.GetProductionQueueType())
                {
                    case LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER:
                        troopSpace += data.GetHousingSpace() * count;
                        break;
                    case LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL:
                        spellSpace += data.GetHousingSpace() * count;
                        break;
                    case LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE:
                        siegeSpace += data.GetHousingSpace() * count;
                        break;
                }
            }

            return this.m_requiredUnits.Size() != 0 &&
                   (playerAvatar.GetAllianceCastleFreeCapacity(LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER) < troopSpace ||
                    playerAvatar.GetAllianceCastleFreeCapacity(LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL) < spellSpace ||
                    playerAvatar.GetAllianceCastleFreeCapacity(LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE) < siegeSpace)
                ? -5
                : 0;
        }
    }
}
