namespace Supercell.Magic.Logic.Message.Battle
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Home;
    using Supercell.Magic.Titan.Message;

    public sealed class BuilderBaseBattleDataMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 21850;

        private LogicClientHome m_home;
        private LogicClientAvatar m_defenderAvatar;
        private LogicClientAvatar m_attackerAvatar;
        private int m_value168;
        private int m_value172;
        private int m_value176;
        private bool m_value180;

        // v17.360.13 BuilderBaseBattleDataMessage::decode (0x100D1DF8C)
        public override void Decode()
        {
            this.m_value168 = this.m_stream.ReadVInt();
            this.m_attackerAvatar = this.m_stream.ReadBoolean() ? new LogicClientAvatar() : null;
            this.m_attackerAvatar?.Decode(this.m_stream);
            this.m_value172 = this.m_stream.ReadVInt();
            this.m_value176 = this.m_stream.ReadVInt();
            this.m_home = this.m_stream.ReadBoolean() ? new LogicClientHome() : null;
            this.m_home?.Decode(this.m_stream);
            this.m_value180 = this.m_stream.ReadBoolean();
            this.m_defenderAvatar = this.m_stream.ReadBoolean() ? new LogicClientAvatar() : null;
            this.m_defenderAvatar?.Decode(this.m_stream);
        }

        // v17.360.13 BuilderBaseBattleDataMessage::encode (0x100D1DE7C)
        public override void Encode()
        {
            this.m_stream.WriteVInt(this.m_value168);
            this.m_stream.WriteBoolean(this.m_attackerAvatar != null);
            this.m_attackerAvatar?.Encode(this.m_stream);
            this.m_stream.WriteVInt(this.m_value172);
            this.m_stream.WriteVInt(this.m_value176);
            this.m_stream.WriteBoolean(this.m_home != null);
            this.m_home?.Encode(this.m_stream);
            this.m_stream.WriteBoolean(this.m_value180);
            this.m_stream.WriteBoolean(this.m_defenderAvatar != null);
            this.m_defenderAvatar?.Encode(this.m_stream);
        }

        public LogicClientHome RemoveHome()
        {
            LogicClientHome home = this.m_home;
            this.m_home = null;
            return home;
        }

        public LogicClientAvatar RemoveDefenderAvatar()
        {
            LogicClientAvatar avatar = this.m_defenderAvatar;
            this.m_defenderAvatar = null;
            return avatar;
        }

        public LogicClientAvatar RemoveAttackerAvatar()
        {
            LogicClientAvatar avatar = this.m_attackerAvatar;
            this.m_attackerAvatar = null;
            return avatar;
        }

        public override void Destruct()
        {
            this.RemoveHome()?.Destruct();
            this.RemoveDefenderAvatar()?.Destruct();
            this.RemoveAttackerAvatar()?.Destruct();
            base.Destruct();
        }

        public BuilderBaseBattleDataMessage() : base(0)
        {
        }

        public override short GetMessageType() => MESSAGE_TYPE;
        public override int GetServiceNodeType() => 27;
    }
}
