namespace Supercell.Magic.Logic.Command.Server
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    internal sealed class LogicAllianceEventContribution
    {
        private LogicLong m_avatarId;
        private long m_contribution;
        private string m_avatarName;

        public long GetContribution() => this.m_contribution;

        public void Decode(ByteStream stream)
        {
            this.m_contribution = stream.ReadVLong();
            this.m_avatarName = stream.ReadString(2048);
            this.m_avatarId = stream.ReadBoolean() ? stream.ReadLong() : null;
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteVLong(this.m_contribution);
            encoder.WriteString(this.m_avatarName);
            encoder.WriteBoolean(this.m_avatarId != null);
            if (this.m_avatarId != null)
                encoder.WriteLong(this.m_avatarId);
        }
    }
}
