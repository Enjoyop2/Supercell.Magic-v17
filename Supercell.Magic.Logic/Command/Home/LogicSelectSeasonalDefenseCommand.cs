namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>Gives a layout another one of the defenses of the season.</summary>
    public sealed class LogicSelectSeasonalDefenseCommand : LogicCommand
    {
        private int m_gameObjectId;
        private int m_layout;
        private bool m_draftMode;
        private bool m_value21;
        private LogicSpecialAbilityData m_archetype;

        public override void Decode(ByteStream stream)
        {
            // v17.360.13 LogicSelectSeasonalDefenseCommand::decode (0x1008D811C)
            base.Decode(stream);
            this.m_draftMode = stream.ReadBoolean();
            this.m_gameObjectId = stream.ReadVInt();
            this.m_archetype = (LogicSpecialAbilityData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.SPECIAL_ABILITY);
            this.m_layout = stream.ReadVInt();
            this.m_value21 = stream.ReadBoolean();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteBoolean(this.m_draftMode);
            encoder.WriteVInt(this.m_gameObjectId);
            ByteStreamHelper.WriteDataReference(encoder, this.m_archetype);
            encoder.WriteVInt(this.m_layout);
            encoder.WriteBoolean(this.m_value21);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SELECT_SEASONAL_DEFENSE;
        }

        public override bool IsCapitalDistrictEditModeCommand()
        {
            return true;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicSelectSeasonalDefenseCommand::execute (0x1008D7FC8)
            if (this.m_layout < 0 || this.m_layout >= LogicLevel.LAYOUT_COUNT)
            {
                return -2;
            }

            LogicGameObject gameObject = level.GetGameObjectManager().GetGameObjectByID(this.m_gameObjectId);

            if (gameObject == null)
            {
                return -1;
            }

            LogicSeasonalDefenseComponent seasonalDefenseComponent = gameObject.GetSeasonalDefenseComponent();

            // The client only looks at the type. Every other building would crash there.
            if (seasonalDefenseComponent == null)
            {
                return -3;
            }

            seasonalDefenseComponent.SetArchetype(this.m_archetype, this.m_layout, this.m_draftMode);
            return 0;
        }
    }
}
