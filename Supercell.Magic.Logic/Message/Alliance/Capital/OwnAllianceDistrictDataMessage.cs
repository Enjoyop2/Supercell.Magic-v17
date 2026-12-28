namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Home;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    /// <summary>v17.360.13 OwnAllianceDistrictDataMessage (0x100d5a224 / 0x100d5a364).</summary>
    public sealed class OwnAllianceDistrictDataMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 23371;

        private int m_value192;
        private LogicClientAvatar m_ownerAvatar;
        private LogicLong m_lockedForEditingByAvatarId;
        private CapitalLoadingContext m_capitalContext;
        private LogicClientHome m_logicClientHome;
        private bool m_value176;
        private LogicClientAvatar m_playerAvatar;

        public OwnAllianceDistrictDataMessage() : base(0) { }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 55;

        public int GetValue192() => this.m_value192;

        public void SetValue192(int value) => this.m_value192 = value;

        public LogicClientAvatar GetOwnerAvatar() => this.m_ownerAvatar;

        public void SetOwnerAvatar(LogicClientAvatar value) => this.m_ownerAvatar = value;

        public LogicLong GetLockedForEditingByAvatarId() => this.m_lockedForEditingByAvatarId;

        public void SetLockedForEditingByAvatarId(LogicLong value) => this.m_lockedForEditingByAvatarId = value;

        public CapitalLoadingContext GetCapitalContext() => this.m_capitalContext;

        public void SetCapitalContext(CapitalLoadingContext value) => this.m_capitalContext = value;

        public LogicClientHome GetLogicClientHome() => this.m_logicClientHome;

        public void SetLogicClientHome(LogicClientHome value) => this.m_logicClientHome = value;

        public bool GetValue176() => this.m_value176;

        public void SetValue176(bool value) => this.m_value176 = value;

        public LogicClientAvatar GetPlayerAvatar() => this.m_playerAvatar;

        public void SetPlayerAvatar(LogicClientAvatar value) => this.m_playerAvatar = value;

        public override void Decode()
        {
            base.Decode();
            this.m_value192 = this.m_stream.ReadVInt();
            this.m_ownerAvatar = this.m_stream.ReadBoolean() ? new LogicClientAvatar() : null;
            this.m_ownerAvatar?.Decode(this.m_stream);
            this.m_lockedForEditingByAvatarId = this.m_stream.ReadBoolean() ? this.m_stream.ReadLong() : null;
            this.m_capitalContext = this.m_stream.ReadBoolean() ? new CapitalLoadingContext() : null;
            this.m_capitalContext?.Decode(this.m_stream);
            this.m_logicClientHome = this.m_stream.ReadBoolean() ? new LogicClientHome() : null;
            this.m_logicClientHome?.Decode(this.m_stream);
            this.m_value176 = this.m_stream.ReadBoolean();
            this.m_playerAvatar = this.m_stream.ReadBoolean() ? new LogicClientAvatar() : null;
            this.m_playerAvatar?.Decode(this.m_stream);
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteVInt(this.m_value192);
            this.m_stream.WriteBoolean(this.m_ownerAvatar != null);
            this.m_ownerAvatar?.Encode(this.m_stream);
            this.m_stream.WriteBoolean(this.m_lockedForEditingByAvatarId != null);
            if (this.m_lockedForEditingByAvatarId != null)
                this.m_stream.WriteLong(this.m_lockedForEditingByAvatarId);
            this.m_stream.WriteBoolean(this.m_capitalContext != null);
            this.m_capitalContext?.Encode(this.m_stream);
            this.m_stream.WriteBoolean(this.m_logicClientHome != null);
            this.m_logicClientHome?.Encode(this.m_stream);
            this.m_stream.WriteBoolean(this.m_value176);
            this.m_stream.WriteBoolean(this.m_playerAvatar != null);
            this.m_playerAvatar?.Encode(this.m_stream);
        }
    }
}
