namespace Supercell.Magic.Logic.Message.Alliance.War
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Home;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    /// <summary>Game.i64 encode/decode at 0x100cd2298 / 0x100cd2338.</summary>
    public sealed class AllianceWarVisitDataMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 29784;

        private int m_value164 = -1;
        private LogicLong m_visitedAvatarId;
        private LogicClientHome m_visitedClientHome;
        private int m_visitType;
        private LogicClientAvatar m_visitorAvatar;
        private LogicData m_value176;

        public AllianceWarVisitDataMessage() : base(0)
        {
        }

        public override void Decode()
        {
            base.Decode();

            this.m_value164 = this.m_stream.ReadInt();
            this.m_visitedAvatarId = this.m_stream.ReadLong();
            this.m_visitedClientHome = new LogicClientHome();
            this.m_visitedClientHome.Decode(this.m_stream);
            this.m_visitType = this.m_stream.ReadInt();
            this.m_visitorAvatar = null;

            if (this.m_stream.ReadBoolean())
            {
                this.m_visitorAvatar = new LogicClientAvatar();
                this.m_visitorAvatar.Decode(this.m_stream);
            }

            this.m_value176 = ByteStreamHelper.ReadDataReference(this.m_stream, LogicDataType.BATTLE_MODIFIER);
        }

        public override void Encode()
        {
            base.Encode();

            this.m_stream.WriteInt(this.m_value164);
            this.m_stream.WriteLong(this.m_visitedAvatarId);
            this.m_visitedClientHome.Encode(this.m_stream);
            this.m_stream.WriteInt(this.m_visitType);
            this.m_stream.WriteBoolean(this.m_visitorAvatar != null);

            if (this.m_visitorAvatar != null)
            {
                this.m_visitorAvatar.Encode(this.m_stream);
            }

            ByteStreamHelper.WriteDataReference(this.m_stream, this.m_value176);
        }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 10;

        public override void Destruct()
        {
            base.Destruct();

            this.m_value164 = -1;
            this.m_visitedAvatarId = null;
            this.m_visitedClientHome = null;
            this.m_visitType = 0;
            this.m_visitorAvatar = null;
            this.m_value176 = null;
        }

        public int GetValue164() => this.m_value164;

        public void SetValue164(int value) => this.m_value164 = value;

        public LogicLong RemoveVisitedAvatarId()
        {
            LogicLong value = this.m_visitedAvatarId;
            this.m_visitedAvatarId = null;
            return value;
        }

        public void SetVisitedAvatarId(LogicLong value) => this.m_visitedAvatarId = value;

        public LogicClientHome RemoveVisitedClientHome()
        {
            LogicClientHome value = this.m_visitedClientHome;
            this.m_visitedClientHome = null;
            return value;
        }

        public void SetVisitedClientHome(LogicClientHome value) => this.m_visitedClientHome = value;

        public int GetVisitType() => this.m_visitType;

        public void SetVisitType(int value) => this.m_visitType = value;

        public LogicClientAvatar RemoveVisitorAvatar()
        {
            LogicClientAvatar value = this.m_visitorAvatar;
            this.m_visitorAvatar = null;
            return value;
        }

        public void SetVisitorAvatar(LogicClientAvatar value) => this.m_visitorAvatar = value;

        public LogicData GetValue176() => this.m_value176;

        public void SetValue176(LogicData value) => this.m_value176 = value;
    }
}
