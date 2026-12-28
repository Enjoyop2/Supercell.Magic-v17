namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicToggleClanCastleSleepCommand : LogicCommand
    {
        private bool m_sleep;
        private int m_gameObjectId;

        public LogicToggleClanCastleSleepCommand()
        {
            // LogicToggleClanCastleSleepCommand.
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_sleep = stream.ReadBoolean();
            this.m_gameObjectId = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteBoolean(this.m_sleep);
            encoder.WriteVInt(this.m_gameObjectId);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.TOGGLE_CLAN_CASTLE_SLEEP;
        }

        public override void Destruct()
        {
            base.Destruct();
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicToggleClanCastleSleepCommand::execute
            if (level.GetHomeOwnerAvatar() != level.GetPlayerAvatar())
            {
                return -3;
            }

            LogicGameObject gameObject = level.GetGameObjectManager().GetGameObjectByID(this.m_gameObjectId);

            if (gameObject == null || gameObject.GetGameObjectType() != LogicGameObjectType.BUILDING)
            {
                return -1;
            }

            LogicBunkerComponent bunkerComponent = gameObject.GetBunkerComponent();

            if (bunkerComponent == null)
            {
                return -4;
            }

            bunkerComponent.SetMode(this.m_sleep ? 1 : 0);
            return 0;
        }
    }
}
