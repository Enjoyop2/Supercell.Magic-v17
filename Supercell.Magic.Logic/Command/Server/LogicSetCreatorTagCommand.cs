namespace Supercell.Magic.Logic.Command.Server
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>The creator that the player supports.</summary>
    public sealed class LogicSetCreatorTagCommand : LogicServerCommand
    {
        private string m_creatorTag;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_creatorTag = stream.ReadStringReference(900000);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteStringReference(this.m_creatorTag);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SET_CREATOR_TAG;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicSetCreatorTagCommand::execute (0x1009A090C)
            if (!LogicDataTables.GetGlobals().IsSupportCreatorEnabled())
            {
                return -1;
            }

            int expirationTime = LogicDataTables.GetGlobals().GetSupportCreatorValidSeconds() + level.GetGameMode().GetCurrentTime();

            level.SetSupportedCreator(this.m_creatorTag, expirationTime);
            level.GetGameListener()?.FinishSetCreatorTag(this.m_creatorTag, expirationTime);
            return 0;
        }
    }
}
