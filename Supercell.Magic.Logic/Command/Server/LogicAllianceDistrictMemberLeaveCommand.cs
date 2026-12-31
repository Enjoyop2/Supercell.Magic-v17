namespace Supercell.Magic.Logic.Command.Server
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public sealed class LogicAllianceDistrictMemberLeaveCommand : LogicServerCommand
    {
        private LogicLong m_avatarId;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_avatarId = stream.ReadLong();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteLong(this.m_avatarId);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.ALLIANCE_DISTRICT_MEMBER_LEAVE;
        }

        public override bool IsCapitalDistrictEditModeCommand()
        {
            return true;
        }

        public override int Execute(LogicLevel level)
        {
            if (this.m_avatarId == null)
            {
                return -1;
            }

            return level.UnoccupyCapitalPlayerHouse(this.m_avatarId) ? 0 : -2;
        }
    }
}
