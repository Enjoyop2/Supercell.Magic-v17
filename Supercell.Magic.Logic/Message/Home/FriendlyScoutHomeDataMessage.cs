namespace Supercell.Magic.Logic.Message.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Home;
    using Supercell.Magic.Logic.Message.Alliance;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public class FriendlyScoutHomeDataMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 26532;

        private int m_currentTimestamp;
        private LogicLong m_visitedAvatarId;
        private LogicLong m_accountId;
        private LogicClientHome m_logicClientHome;
        private int m_visitType;
        private LogicClientAvatar m_visitorAvatar;
        private LogicLong m_streamEntryId;
        private CapitalLoadingContext m_capitalContext;
        private LogicData m_battleModifierData;

        public FriendlyScoutHomeDataMessage() : this(0)
        {
            // FriendlyScoutHomeDataMessage.
        }

        public FriendlyScoutHomeDataMessage(short messageVersion) : base(messageVersion)
        {
            this.m_currentTimestamp = -1;
        }

        public override void Decode()
        {
            base.Decode();

            this.m_currentTimestamp = this.m_stream.ReadInt();
            this.m_visitedAvatarId = this.m_stream.ReadLong();
            this.m_accountId = this.m_stream.ReadLong();

            this.m_logicClientHome = new LogicClientHome();
            this.m_logicClientHome.Decode(this.m_stream);

            this.m_visitType = this.m_stream.ReadInt();

            if (this.m_stream.ReadBoolean())
            {
                this.m_visitorAvatar = new LogicClientAvatar();
                this.m_visitorAvatar.Decode(this.m_stream);
            }

            this.m_streamEntryId = this.m_stream.ReadLong();

            if (this.m_stream.ReadBoolean())
            {
                this.m_capitalContext = new CapitalLoadingContext();
                this.m_capitalContext.Decode(this.m_stream);
            }

            this.m_battleModifierData = ByteStreamHelper.ReadDataReference(this.m_stream, LogicDataType.BATTLE_MODIFIER);
        }

        public override void Encode()
        {
            base.Encode();

            this.m_stream.WriteInt(this.m_currentTimestamp);
            this.m_stream.WriteLong(this.m_visitedAvatarId);
            this.m_stream.WriteLong(this.m_accountId);
            this.m_logicClientHome.Encode(this.m_stream);
            this.m_stream.WriteInt(this.m_visitType);

            if (this.m_visitorAvatar != null)
            {
                this.m_stream.WriteBoolean(true);
                this.m_visitorAvatar.Encode(this.m_stream);
            }
            else
            {
                this.m_stream.WriteBoolean(false);
            }

            this.m_stream.WriteLong(this.m_streamEntryId);

            if (this.m_capitalContext != null)
            {
                this.m_stream.WriteBoolean(true);
                this.m_capitalContext.Encode(this.m_stream);
            }
            else
            {
                this.m_stream.WriteBoolean(false);
            }

            ByteStreamHelper.WriteDataReference(this.m_stream, this.m_battleModifierData);
        }

        public override short GetMessageType()
        {
            return FriendlyScoutHomeDataMessage.MESSAGE_TYPE;
        }

        public override int GetServiceNodeType()
        {
            return 9;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_currentTimestamp = -1;
            this.m_visitedAvatarId = null;
            this.m_accountId = null;
            this.m_logicClientHome = null;
            this.m_visitType = 0;
            this.m_visitorAvatar = null;
            this.m_streamEntryId = null;
            this.m_capitalContext = null;
            this.m_battleModifierData = null;
        }

        public int GetCurrentTimestamp()
        {
            return this.m_currentTimestamp;
        }

        public void SetCurrentTimestamp(int value)
        {
            this.m_currentTimestamp = value;
        }

        public LogicLong RemoveVisitedAvatarId()
        {
            LogicLong tmp = this.m_visitedAvatarId;
            this.m_visitedAvatarId = null;
            return tmp;
        }

        public void SetVisitedAvatarId(LogicLong value)
        {
            this.m_visitedAvatarId = value;
        }

        public LogicLong GetAccountId()
        {
            return this.m_accountId;
        }

        public void SetAccountId(LogicLong value)
        {
            this.m_accountId = value;
        }

        public LogicClientHome RemoveLogicClientHome()
        {
            LogicClientHome tmp = this.m_logicClientHome;
            this.m_logicClientHome = null;
            return tmp;
        }

        public void SetLogicClientHome(LogicClientHome value)
        {
            this.m_logicClientHome = value;
        }

        public int GetVisitType()
        {
            return this.m_visitType;
        }

        public void SetVisitType(int value)
        {
            this.m_visitType = value;
        }

        public LogicClientAvatar RemoveVisitorAvatar()
        {
            LogicClientAvatar tmp = this.m_visitorAvatar;
            this.m_visitorAvatar = null;
            return tmp;
        }

        public void SetVisitorAvatar(LogicClientAvatar value)
        {
            this.m_visitorAvatar = value;
        }

        public LogicLong RemoveStreamEntryId()
        {
            LogicLong tmp = this.m_streamEntryId;
            this.m_streamEntryId = null;
            return tmp;
        }

        public void SetStreamEntryId(LogicLong value)
        {
            this.m_streamEntryId = value;
        }

        public CapitalLoadingContext RemoveCapitalContext()
        {
            CapitalLoadingContext tmp = this.m_capitalContext;
            this.m_capitalContext = null;
            return tmp;
        }

        public void SetCapitalContext(CapitalLoadingContext value)
        {
            this.m_capitalContext = value;
        }

        public LogicData GetBattleModifierData()
        {
            return this.m_battleModifierData;
        }

        public void SetBattleModifierData(LogicData value)
        {
            this.m_battleModifierData = value;
        }
    }
}