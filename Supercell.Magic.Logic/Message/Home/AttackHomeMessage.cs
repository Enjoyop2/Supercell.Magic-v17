namespace Supercell.Magic.Logic.Message.Home
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public class AttackHomeMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 14868;

        private LogicLong m_homeId;
        private int m_attackSource;
        private LogicLong m_avatarStreamEntryId;

        public AttackHomeMessage() : this(0)
        {
            // AttackHomeMessage.
        }

        public AttackHomeMessage(short messageVersion) : base(messageVersion)
        {
            this.m_attackSource = -1;
        }

        public override void Decode()
        {
            base.Decode();

            this.m_homeId = this.m_stream.ReadLong();
            this.m_attackSource = this.m_stream.ReadInt();
            this.m_avatarStreamEntryId = this.m_stream.ReadLong();
        }

        public override void Encode()
        {
            base.Encode();

            this.m_stream.WriteLong(this.m_homeId);
            this.m_stream.WriteInt(this.m_attackSource);
            this.m_stream.WriteLong(this.m_avatarStreamEntryId);
        }

        public override short GetMessageType()
        {
            return AttackHomeMessage.MESSAGE_TYPE;
        }

        public override int GetServiceNodeType()
        {
            return 10;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_homeId = null;
            this.m_attackSource = -1;
            this.m_avatarStreamEntryId = null;
        }

        public LogicLong RemoveHomeId()
        {
            LogicLong tmp = this.m_homeId;
            this.m_homeId = null;
            return tmp;
        }

        public void SetHomeId(LogicLong value)
        {
            this.m_homeId = value;
        }

        public int GetAttackSource()
        {
            return this.m_attackSource;
        }

        public void SetAttackSource(int value)
        {
            this.m_attackSource = value;
        }

        public LogicLong GetAvatarStreamEntryId()
        {
            return this.m_avatarStreamEntryId;
        }

        public void SetAvatarStreamEntryId(LogicLong value)
        {
            this.m_avatarStreamEntryId = value;
        }
    }
}