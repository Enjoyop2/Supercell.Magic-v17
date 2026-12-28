namespace Supercell.Magic.Logic.Command.Home
{
    using System.Linq;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>Asks the server to support a creator.</summary>
    public sealed class LogicStartSetCreatorTagCommand : LogicCommand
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
            return LogicCommandType.START_SET_CREATOR_TAG;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicStartSetCreatorTagCommand::execute (0x100927CE8)
            if (this.m_creatorTag.EnumerateRunes().Count() > 20)
            {
                return -1;
            }

            level.GetGameListener()?.Slot1656(this.m_creatorTag);
            return 0;
        }
    }
}
