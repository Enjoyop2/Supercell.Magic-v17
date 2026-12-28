namespace Supercell.Magic.Logic.Message.Home
{
    using System;
    using System.IO;
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Home;
    using Supercell.Magic.Titan.Message;

    public class OwnHomeDataMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 25195;

        private int m_secondsSinceLastMaintenance;
        private int m_currentTimestamp;
        private int m_secondsSinceLastSave;
        private int m_reengagementSeconds;

        private int m_mapId;
        private int m_layoutId;
        public LegendsMatchmakingInfo LegendsMatchmakingInfo;
        public long HomeValue192 { get; set; }
        public long HomeValue200 { get; set; }
        public long HomeValue208 { get; set; }
        public int[] ExtraInts { get; set; } = Array.Empty<int>();

        private LogicClientAvatar m_logicClientAvatar;
        private LogicClientHome m_logicClientHome;

        public OwnHomeDataMessage() : this(0)
        {
            // OwnHomeDataMessage.
        }

        public OwnHomeDataMessage(short messageVersion) : base(messageVersion)
        {
            // OwnHomeDataMessage.
        }

        public override void Decode()
        {
            base.Decode();

            // Matches v17.360.13 OwnHomeDataMessage::decode (0x100da3b88)
            this.m_secondsSinceLastSave = this.m_stream.ReadInt();
            this.m_secondsSinceLastMaintenance = this.m_stream.ReadInt();
            this.m_currentTimestamp = this.m_stream.ReadInt();

            this.m_logicClientHome = new LogicClientHome();
            this.m_logicClientHome.Decode(this.m_stream);
            this.m_logicClientAvatar = new LogicClientAvatar();
            this.m_logicClientAvatar.Decode(this.m_stream);

            this.m_mapId = this.m_stream.ReadInt();
            this.m_layoutId = this.m_stream.ReadInt();

            this.HomeValue192 = this.m_stream.ReadLongLong();
            this.HomeValue200 = this.m_stream.ReadLongLong();
            this.HomeValue208 = this.m_stream.ReadLongLong();

            this.m_reengagementSeconds = this.m_stream.ReadInt();

            if (this.m_logicClientAvatar.GetMatchmakingType() == 1)
            {
                this.LegendsMatchmakingInfo = new LegendsMatchmakingInfo();
                this.LegendsMatchmakingInfo.Decode(this.m_stream);
            }
            else
            {
                this.LegendsMatchmakingInfo = null;
            }

            int extraIntCount = Math.Clamp(this.m_stream.ReadInt(), 0, 1000);
            if (extraIntCount > (this.m_stream.GetLength() - this.m_stream.GetOffset()) / sizeof(int))
                throw new InvalidDataException("Invalid OwnHomeDataMessage extra integer count.");

            this.ExtraInts = new int[extraIntCount];
            for (int i = 0; i < extraIntCount; i++)
                this.ExtraInts[i] = this.m_stream.ReadInt();
        }

        public override void Encode()
        {
            base.Encode();

            // Matches v17.360.13 OwnHomeDataMessage::encode (0x100da3a84)
            this.m_stream.WriteInt(this.m_secondsSinceLastSave);
            this.m_stream.WriteInt(this.m_secondsSinceLastMaintenance);
            this.m_stream.WriteInt(this.m_currentTimestamp);

            this.m_logicClientHome.Encode(this.m_stream);
            this.m_logicClientAvatar.Encode(this.m_stream);

            this.m_stream.WriteInt(this.m_mapId);
            this.m_stream.WriteInt(this.m_layoutId);

            this.m_stream.WriteLongLong(this.HomeValue192);
            this.m_stream.WriteLongLong(this.HomeValue200);
            this.m_stream.WriteLongLong(this.HomeValue208);

            this.m_stream.WriteInt(this.m_reengagementSeconds);

            if (this.m_logicClientAvatar.GetMatchmakingType() == 1)
            {
                this.LegendsMatchmakingInfo.Encode(this.m_stream);
            }

            int extraIntCount = this.ExtraInts?.Length ?? 0;
            this.m_stream.WriteInt(extraIntCount);
            for (int i = 0; i < extraIntCount; i++)
                this.m_stream.WriteInt(this.ExtraInts[i]);
        }

        public override short GetMessageType()
        {
            return OwnHomeDataMessage.MESSAGE_TYPE;
        }

        public override int GetServiceNodeType()
        {
            return 10;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_logicClientHome = null;
            this.m_logicClientAvatar = null;
        }

        public int GetCurrentTimestamp()
        {
            return this.m_currentTimestamp;
        }

        public void SetCurrentTimestamp(int value)
        {
            this.m_currentTimestamp = value;
        }

        public int GetSecondsSinceLastSave()
        {
            return this.m_secondsSinceLastSave;
        }

        public void SetSecondsSinceLastSave(int value)
        {
            this.m_secondsSinceLastSave = value;
        }

        public int GetSecondsSinceLastMaintenance()
        {
            return this.m_secondsSinceLastMaintenance;
        }

        public void SetSecondsSinceLastMaintenance(int value)
        {
            this.m_secondsSinceLastMaintenance = value;
        }

        public int GetReengagementSeconds()
        {
            return this.m_reengagementSeconds;
        }

        public void SetReengagementSeconds(int value)
        {
            this.m_reengagementSeconds = value;
        }

        public int GetMapId()
        {
            return this.m_mapId;
        }

        public void SetMapId(int value)
        {
            this.m_mapId = value;
        }

        public int GetLayoutId()
        {
            return this.m_layoutId;
        }

        public void SetLayoutId(int value)
        {
            this.m_layoutId = value;
        }

        public LogicClientHome RemoveLogicClientHome()
        {
            LogicClientHome tmp = this.m_logicClientHome;
            this.m_logicClientHome = null;
            return tmp;
        }

        public void SetLogicClientHome(LogicClientHome logicClientHome)
        {
            this.m_logicClientHome = logicClientHome;
        }

        public LogicClientAvatar RemoveLogicClientAvatar()
        {
            LogicClientAvatar tmp = this.m_logicClientAvatar;
            this.m_logicClientAvatar = null;
            return tmp;
        }

        public void SetLogicClientAvatar(LogicClientAvatar logicClientAvatar)
        {
            this.m_logicClientAvatar = logicClientAvatar;
        }
    }
}
