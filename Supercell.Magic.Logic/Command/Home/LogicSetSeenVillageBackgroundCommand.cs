namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicSetSeenVillageBackgroundCommand : LogicCommand
    {
        private LogicVillageBackgroundData m_backgroundData;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_backgroundData = ByteStreamHelper.ReadDataReference(stream, LogicDataType.VILLAGE_BACKGROUND) as LogicVillageBackgroundData;
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            ByteStreamHelper.WriteDataReference(encoder, this.m_backgroundData);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SET_SEEN_VILLAGE_BACKGROUND;
        }

        public override int Execute(LogicLevel level)
        {
            if (this.m_backgroundData == null)
            {
                return -2;
            }

            return level.AddSeenVillageBackground(this.m_backgroundData) ? 0 : -1;
        }
    }
}
