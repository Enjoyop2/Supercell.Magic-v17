namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicRefreshDefensiveLayoutCommand : LogicCommand
    {
        private bool m_draft;
        private int m_layoutId;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_draft = stream.ReadBoolean();
            this.m_layoutId = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteBoolean(this.m_draft);
            encoder.WriteVInt(this.m_layoutId);
        }

        public override int Execute(LogicLevel level)
        {
            if ((uint) this.m_layoutId > 13)
                return -1;
            var components = level.GetComponentManager().GetComponents(LogicComponentType.BUILDING_VARIANT);
            for (int i = 0; i < components.Size(); i++)
                ((LogicBuildingVariantComponent) components[i]).RefreshState(this.m_layoutId, this.m_draft);
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.REFRESH_DEFENSIVE_LAYOUT;
        }
    }
}
