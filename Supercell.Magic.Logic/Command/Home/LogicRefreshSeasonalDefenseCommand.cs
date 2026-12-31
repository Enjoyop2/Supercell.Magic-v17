namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicRefreshSeasonalDefenseCommand : LogicCommand
    {
        private int m_layout;
        private bool m_draftMode;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_draftMode = stream.ReadBoolean();
            this.m_layout = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteBoolean(this.m_draftMode);
            encoder.WriteVInt(this.m_layout);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.REFRESH_SEASONAL_DEFENSE;
        }

        public override int Execute(LogicLevel level)
        {
            if ((uint) this.m_layout >= LogicLevel.LAYOUT_COUNT)
            {
                return -1;
            }

            LogicArrayList<LogicComponent> components = level.GetComponentManager().GetComponents(LogicComponentType.SEASONAL_DEFENSE);

            for (int i = 0; i < components.Size(); i++)
            {
                ((LogicSeasonalDefenseComponent) components[i]).RefreshState(this.m_layout, this.m_draftMode);
            }

            return 0;
        }
    }
}
