namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Unit;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Util;

    /// <summary>Empties an army. A saved one also goes to the end of the list.</summary>
    public sealed class LogicClearArmyLoadoutCommand : LogicCommand
    {
        private int m_loadoutIndex;
        private int m_loadoutType;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_loadoutIndex = stream.ReadVInt();
            this.m_loadoutType = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteVInt(this.m_loadoutIndex);
            encoder.WriteVInt(this.m_loadoutType);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.CLEAR_ARMY_LOADOUT;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicClearArmyLoadoutCommand::execute (0x10085ED40)
            if (!level.GetLiveGlobalManager().IsArmyLoadoutsEnabled())
            {
                return -1;
            }

            if (this.m_loadoutType < LogicArmyLoadout.TYPE_ACTIVE || this.m_loadoutType > LogicArmyLoadout.TYPE_FRIENDLY)
            {
                return -3;
            }

            LogicArmyLoadout loadout = level.GetArmyLoadout(this.m_loadoutType, this.m_loadoutIndex);

            for (int i = 0; i < LogicArmySlotType.COUNT; i++)
            {
                loadout.ClearSlots(i);
            }

            loadout.TryInsertEmptyHeroSlots(level.GetHomeOwnerAvatar().GetNumHeroSlots() - 1);
            loadout.SetCustomName(string.Empty);

            if (this.m_loadoutType == LogicArmyLoadout.TYPE_ACTIVE)
            {
                level.ApplyActiveArmyLoadout(false);
            }
            else if (this.m_loadoutType == LogicArmyLoadout.TYPE_FRIENDLY)
            {
                level.ApplyFriendlyArmyLoadoutToUnits();
                level.ApplyFriendlyArmyLoadoutToHeroes();
                level.GetHomeOwnerAvatar().SetFriendlyAllianceUnits(level.GetFriendlyArmyLoadout());
            }
            else
            {
                LogicArrayList<LogicArmyLoadout> savedLoadouts = level.GetSavedArmyLoadouts();

                savedLoadouts.Remove(this.m_loadoutIndex);
                savedLoadouts.Add(loadout);
            }

            return 0;
        }
    }
}
