namespace Supercell.Magic.Logic.Message.Home
{
    using Supercell.Magic.Titan.Message;

    public class GoHomeMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 10936;

        private int m_mode;
        private int m_editLayout;
        private int m_antihackFlags;
        private bool m_value156;

        public GoHomeMessage() : this(0)
        {
            // GoHomeMessage.
        }

        public GoHomeMessage(short messageVersion) : base(messageVersion)
        {
            // GoHomeMessage.
        }

        public override void Decode()
        {
            base.Decode();

            int modeAndFlags = this.m_stream.ReadInt();
            int editLayoutAndFlags = this.m_stream.ReadInt();

            this.m_mode = (modeAndFlags & 0x8000) != 0 ? -(modeAndFlags & 0x7FFF) : modeAndFlags & 0x7FFF;
            this.m_editLayout = (editLayoutAndFlags & 0x8000) != 0 ? -(editLayoutAndFlags & 0x7FFF) : editLayoutAndFlags & 0x7FFF;
            this.m_antihackFlags = (modeAndFlags & ~0xFFFF) | (int) ((uint) editLayoutAndFlags >> 16);

            this.m_value156 = this.m_stream.ReadBoolean();
        }

        public override void Encode()
        {
            base.Encode();

            // Each number carries a value in its low half, with a sign bit, and half of the flags in its high half.
            this.m_stream.WriteInt((this.m_antihackFlags & ~0xFFFF) | (this.m_mode < 0 ? -this.m_mode | 0x8000 : this.m_mode));
            this.m_stream.WriteInt((this.m_antihackFlags << 16) | (this.m_editLayout < 0 ? -this.m_editLayout | 0x8000 : this.m_editLayout));

            this.m_stream.WriteBoolean(this.m_value156);
        }

        public override short GetMessageType()
        {
            return GoHomeMessage.MESSAGE_TYPE;
        }

        public override int GetServiceNodeType()
        {
            return 10;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_mode = 0;
            this.m_editLayout = 0;
            this.m_antihackFlags = 0;
            this.m_value156 = false;
        }

        public int GetMode()
        {
            return this.m_mode;
        }

        public void SetMode(int value)
        {
            this.m_mode = value;
        }

        public int GetEditLayout()
        {
            return this.m_editLayout;
        }

        public void SetEditLayout(int value)
        {
            this.m_editLayout = value;
        }

        public int GetAntihackFlags()
        {
            return this.m_antihackFlags;
        }

        public void SetAntihackFlags(int value)
        {
            this.m_antihackFlags = value;
        }

        public bool GetValue156()
        {
            return this.m_value156;
        }

        public void SetValue156(bool value)
        {
            this.m_value156 = value;
        }
    }
}