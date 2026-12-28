namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>The player chooses the layout that defends in friendly wars.</summary>
    public sealed class LogicSelectWarBaseForArrangedWar : LogicCommand
    {
        private int m_layoutId;

        public override void Decode(ByteStream stream)
        {
            this.m_layoutId = stream.ReadInt();

            base.Decode(stream);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteInt(this.m_layoutId);

            base.Encode(encoder);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SELECT_WAR_BASE_FOR_ARRANGED_WAR;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicSelectWarBaseForArrangedWar::execute (0x1008D9188)
            if (this.m_layoutId < 0 || this.m_layoutId > 12)
            {
                return -5;
            }

            switch (this.m_layoutId)
            {
                case 6:
                    return -1;
                case 7:
                    return -2;
                case 12:
                    return -21;
            }

            if (level.GetVillageType() != 0)
            {
                return -3;
            }

            if (level.IsLayoutLocked(this.m_layoutId))
            {
                return -4;
            }

            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (playerAvatar == null)
            {
                return -10;
            }

            if (level.GetLayoutCooldownEditTicks(this.m_layoutId) > 0 && (level.GetHomeOwnerAvatar() == null || level.GetHomeOwnerAvatar().GetHasBeenInArrangedWar()))
            {
                return -7;
            }

            level.SaveLayout(this.m_layoutId, 7);
            level.SetArrangedWarBase(true);
            playerAvatar.GetChangeListener().Slot808();
            level.GetGameListener().ArrangedWarBaseSelected();
            return 0;
        }
    }
}
