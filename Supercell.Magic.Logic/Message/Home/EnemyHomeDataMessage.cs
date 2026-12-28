namespace Supercell.Magic.Logic.Message.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Home;
    using Supercell.Magic.Logic.Message.Alliance;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public class EnemyHomeDataMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 21940;

        private int m_secondsSinceLastSave;
        private int m_secondsToLatestMaintenance;
        private int m_currentTimeInSecondsSinceEpoch;
        private LogicClientHome m_logicClientHome;
        private LogicClientAvatar m_ownerLogicClientAvatar;
        private LogicClientAvatar m_attackerLogicClientAvatar;
        private int m_attackSource;
        private int m_layoutType;
        private LogicLong m_avatarStreamEntryId;
        private CapitalLoadingContext m_capitalContext;
        private LogicData m_battleModifierData;

        public EnemyHomeDataMessage() : this(0)
        {
            // EnemyHomeDataMessage.
        }

        public EnemyHomeDataMessage(short messageVersion) : base(messageVersion)
        {
            this.m_secondsToLatestMaintenance = -1;
            this.m_currentTimeInSecondsSinceEpoch = -1;
            this.m_attackSource = -1;
        }

        public override void Decode()
        {
            base.Decode();

            this.m_secondsSinceLastSave = this.m_stream.ReadInt();
            this.m_secondsToLatestMaintenance = this.m_stream.ReadInt();
            this.m_currentTimeInSecondsSinceEpoch = this.m_stream.ReadInt();

            this.m_logicClientHome = new LogicClientHome();
            this.m_logicClientHome.Decode(this.m_stream);

            this.m_ownerLogicClientAvatar = new LogicClientAvatar();
            this.m_ownerLogicClientAvatar.Decode(this.m_stream);

            this.m_attackerLogicClientAvatar = new LogicClientAvatar();
            this.m_attackerLogicClientAvatar.Decode(this.m_stream);

            this.m_attackSource = this.m_stream.ReadInt();
            this.m_layoutType = this.m_stream.ReadInt();

            if (this.m_stream.ReadBoolean())
            {
                this.m_avatarStreamEntryId = this.m_stream.ReadLong();
            }

            if (this.m_stream.ReadBoolean())
            {
                this.m_capitalContext = new CapitalLoadingContext();
                this.m_capitalContext.Decode(this.m_stream);
            }

            if (!this.m_stream.IsAtEnd())
            {
                this.m_battleModifierData = ByteStreamHelper.ReadDataReference(this.m_stream, LogicDataType.BATTLE_MODIFIER);
            }
        }

        public override void Encode()
        {
            base.Encode();

            this.m_stream.WriteInt(this.m_secondsSinceLastSave);
            this.m_stream.WriteInt(this.m_secondsToLatestMaintenance);
            this.m_stream.WriteInt(this.m_currentTimeInSecondsSinceEpoch);
            this.m_logicClientHome.Encode(this.m_stream);
            this.m_ownerLogicClientAvatar.Encode(this.m_stream);
            this.m_attackerLogicClientAvatar.Encode(this.m_stream);
            this.m_stream.WriteInt(this.m_attackSource);
            this.m_stream.WriteInt(this.m_layoutType);

            if (this.m_avatarStreamEntryId != null)
            {
                this.m_stream.WriteBoolean(true);
                this.m_stream.WriteLong(this.m_avatarStreamEntryId);
            }
            else
            {
                this.m_stream.WriteBoolean(false);
            }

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
            return EnemyHomeDataMessage.MESSAGE_TYPE;
        }

        public override int GetServiceNodeType()
        {
            return 10;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_secondsSinceLastSave = 0;
            this.m_secondsToLatestMaintenance = -1;
            this.m_currentTimeInSecondsSinceEpoch = -1;
            this.m_logicClientHome = null;
            this.m_ownerLogicClientAvatar = null;
            this.m_attackerLogicClientAvatar = null;
            this.m_attackSource = -1;
            this.m_layoutType = 0;
            this.m_avatarStreamEntryId = null;
            this.m_capitalContext = null;
            this.m_battleModifierData = null;
        }

        public int GetSecondsSinceLastSave()
        {
            return this.m_secondsSinceLastSave;
        }

        public void SetSecondsSinceLastSave(int value)
        {
            this.m_secondsSinceLastSave = value;
        }

        public int GetSecondsToLatestMaintenance()
        {
            return this.m_secondsToLatestMaintenance;
        }

        public void SetSecondsToLatestMaintenance(int value)
        {
            this.m_secondsToLatestMaintenance = value;
        }

        public int GetCurrentTimeInSecondsSinceEpoch()
        {
            return this.m_currentTimeInSecondsSinceEpoch;
        }

        public void SetCurrentTimeInSecondsSinceEpoch(int value)
        {
            this.m_currentTimeInSecondsSinceEpoch = value;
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

        public LogicClientAvatar RemoveOwnerLogicClientAvatar()
        {
            LogicClientAvatar tmp = this.m_ownerLogicClientAvatar;
            this.m_ownerLogicClientAvatar = null;
            return tmp;
        }

        public void SetOwnerLogicClientAvatar(LogicClientAvatar value)
        {
            this.m_ownerLogicClientAvatar = value;
        }

        public LogicClientAvatar RemoveAttackerLogicClientAvatar()
        {
            LogicClientAvatar tmp = this.m_attackerLogicClientAvatar;
            this.m_attackerLogicClientAvatar = null;
            return tmp;
        }

        public void SetAttackerLogicClientAvatar(LogicClientAvatar value)
        {
            this.m_attackerLogicClientAvatar = value;
        }

        public int GetAttackSource()
        {
            return this.m_attackSource;
        }

        public void SetAttackSource(int value)
        {
            this.m_attackSource = value;
        }

        public int GetLayoutType()
        {
            return this.m_layoutType;
        }

        public void SetLayoutType(int value)
        {
            this.m_layoutType = value;
        }

        public LogicLong RemoveAvatarStreamEntryId()
        {
            LogicLong tmp = this.m_avatarStreamEntryId;
            this.m_avatarStreamEntryId = null;
            return tmp;
        }

        public void SetAvatarStreamEntryId(LogicLong value)
        {
            this.m_avatarStreamEntryId = value;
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