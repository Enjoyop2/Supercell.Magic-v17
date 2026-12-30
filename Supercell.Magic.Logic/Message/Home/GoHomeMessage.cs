using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Home
{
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

			int modeAndFlags = m_stream.ReadInt();
			int editLayoutAndFlags = m_stream.ReadInt();

			m_mode = (modeAndFlags & 0x8000) != 0 ? -(modeAndFlags & 0x7FFF) : modeAndFlags & 0x7FFF;
			m_editLayout = (editLayoutAndFlags & 0x8000) != 0 ? -(editLayoutAndFlags & 0x7FFF) : editLayoutAndFlags & 0x7FFF;
			m_antihackFlags = (modeAndFlags & ~0xFFFF) | (int)((uint)editLayoutAndFlags >> 16);

			m_value156 = m_stream.ReadBoolean();
		}

		public override void Encode()
		{
			base.Encode();

			// Each number carries a value in its low half, with a sign bit, and half of the flags in its high half.
			m_stream.WriteInt((m_antihackFlags & ~0xFFFF) | (m_mode < 0 ? -m_mode | 0x8000 : m_mode));
			m_stream.WriteInt((m_antihackFlags << 16) | (m_editLayout < 0 ? -m_editLayout | 0x8000 : m_editLayout));

			m_stream.WriteBoolean(m_value156);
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

			m_mode = 0;
			m_editLayout = 0;
			m_antihackFlags = 0;
			m_value156 = false;
		}

		public int GetMode()
		{
			return m_mode;
		}

		public void SetMode(int value)
		{
			m_mode = value;
		}

		public int GetEditLayout()
		{
			return m_editLayout;
		}

		public void SetEditLayout(int value)
		{
			m_editLayout = value;
		}

		public int GetAntihackFlags()
		{
			return m_antihackFlags;
		}

		public void SetAntihackFlags(int value)
		{
			m_antihackFlags = value;
		}

		public bool GetValue156()
		{
			return m_value156;
		}

		public void SetValue156(bool value)
		{
			m_value156 = value;
		}
	}
}