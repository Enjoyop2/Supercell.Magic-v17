namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Unit;
    using Supercell.Magic.Titan.DataStream;
    using LogicArmySlotType = Supercell.Magic.Logic.Unit.LogicArmySlotType;

    /// <summary>Switches the mode of a hero in an army.</summary>
    public sealed class LogicSelectHeroModeInArmyLoadoutCommand : LogicCommand
    {
        private int m_loadoutType;
        private int m_heroMode;
        private int m_loadoutIndex;
        private int m_heroSlotIndex;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_loadoutType = stream.ReadVInt();
            this.m_heroMode = stream.ReadVInt();
            this.m_loadoutIndex = stream.ReadVInt();
            this.m_heroSlotIndex = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteVInt(this.m_loadoutType);
            encoder.WriteVInt(this.m_heroMode);
            encoder.WriteVInt(this.m_loadoutIndex);
            encoder.WriteVInt(this.m_heroSlotIndex);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SELECT_HERO_MODE_IN_ARMY_LOADOUT;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicSelectHeroModeInArmyLoadoutCommand::execute (0x1008D336C)
            if (!level.GetLiveGlobalManager().IsArmyLoadoutsEnabled())
            {
                return -1;
            }

            if (this.m_heroSlotIndex < 0)
            {
                return -3;
            }

            LogicArmyLoadout loadout = level.GetArmyLoadout(this.m_loadoutType, this.m_loadoutIndex);

            if (this.m_heroSlotIndex >= loadout.GetSlotsCount(LogicArmySlotType.HERO))
            {
                return -5;
            }

            LogicHeroArmySlot slot = loadout.GetHeroSlotAt(this.m_heroSlotIndex);

            if (this.m_heroMode == slot.GetHeroMode())
            {
                return 0;
            }

            if (!slot.TrySetHeroMode(this.m_heroMode))
            {
                return -6;
            }

            if (this.m_loadoutType == LogicArmyLoadout.TYPE_ACTIVE)
            {
                LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

                playerAvatar.SetHeroMode(slot.GetHeroData(), this.m_heroMode);
                playerAvatar.GetChangeListener().CommodityCountChanged(3, slot.GetHeroData(), this.m_heroMode);
            }

            return 0;
        }
    }
}
