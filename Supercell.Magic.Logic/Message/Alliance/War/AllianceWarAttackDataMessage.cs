namespace Supercell.Magic.Logic.Message.Alliance.War
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Home;
    using Supercell.Magic.Titan.Message;

    public sealed class AllianceWarAttackDataMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 22908;

        private LogicClientAvatar m_attackerAvatar;
        private LogicClientHome m_defenderClientHome;
        private LogicClientAvatar m_defenderAvatar;
        private int m_currentTimeSecondsSinceEpoch;
        private int m_warType;
        private LogicData m_battleModifier;

        public AllianceWarAttackDataMessage() : base(0)
        {
        }

        public override void Decode()
        {
            base.Decode();

            this.m_attackerAvatar = new LogicClientAvatar();
            this.m_attackerAvatar.Decode(this.m_stream);
            this.m_defenderClientHome = new LogicClientHome();
            this.m_defenderClientHome.Decode(this.m_stream);
            this.m_defenderAvatar = new LogicClientAvatar();
            this.m_defenderAvatar.Decode(this.m_stream);
            this.m_currentTimeSecondsSinceEpoch = this.m_stream.ReadInt();
            this.m_warType = this.m_stream.ReadInt();
            this.m_battleModifier = this.m_stream.IsAtEnd() ? null : ByteStreamHelper.ReadDataReference(this.m_stream, LogicDataType.BATTLE_MODIFIER);
        }

        public override void Encode()
        {
            base.Encode();

            this.m_attackerAvatar.Encode(this.m_stream);
            this.m_defenderClientHome.Encode(this.m_stream);
            this.m_defenderAvatar.Encode(this.m_stream);
            this.m_stream.WriteInt(this.m_currentTimeSecondsSinceEpoch);
            this.m_stream.WriteInt(this.m_warType);
            ByteStreamHelper.WriteDataReference(this.m_stream, this.m_battleModifier);
        }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 10;

        public override void Destruct()
        {
            base.Destruct();

            this.m_attackerAvatar = null;
            this.m_defenderClientHome = null;
            this.m_defenderAvatar = null;
            this.m_currentTimeSecondsSinceEpoch = 0;
            this.m_warType = 0;
            this.m_battleModifier = null;
        }

        public LogicClientAvatar RemoveAttackerAvatar()
        {
            LogicClientAvatar value = this.m_attackerAvatar;
            this.m_attackerAvatar = null;
            return value;
        }

        public void SetAttackerAvatar(LogicClientAvatar value) => this.m_attackerAvatar = value;

        public LogicClientHome RemoveDefenderClientHome()
        {
            LogicClientHome value = this.m_defenderClientHome;
            this.m_defenderClientHome = null;
            return value;
        }

        public void SetDefenderClientHome(LogicClientHome value) => this.m_defenderClientHome = value;

        public LogicClientAvatar RemoveDefenderAvatar()
        {
            LogicClientAvatar value = this.m_defenderAvatar;
            this.m_defenderAvatar = null;
            return value;
        }

        public void SetDefenderAvatar(LogicClientAvatar value) => this.m_defenderAvatar = value;

        public int GetCurrentTimeSecondsSinceEpoch() => this.m_currentTimeSecondsSinceEpoch;

        public void SetCurrentTimeSecondsSinceEpoch(int value) => this.m_currentTimeSecondsSinceEpoch = value;

        public int GetWarType() => this.m_warType;

        public void SetWarType(int value) => this.m_warType = value;

        public LogicData GetBattleModifier() => this.m_battleModifier;

        public void SetBattleModifier(LogicData value) => this.m_battleModifier = value;
    }
}
