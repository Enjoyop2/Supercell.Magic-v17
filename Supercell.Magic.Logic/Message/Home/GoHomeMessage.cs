using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Home
{
	public class GoHomeMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 10936;

		private int i_mode;
		private int i_editLayout;
		private int i_antihackFlags;
		private bool b_value156;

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

			i_mode = (modeAndFlags & 0x8000) != 0 ? -(modeAndFlags & 0x7FFF) : modeAndFlags & 0x7FFF;
			i_editLayout = (editLayoutAndFlags & 0x8000) != 0 ? -(editLayoutAndFlags & 0x7FFF) : editLayoutAndFlags & 0x7FFF;
			i_antihackFlags = (modeAndFlags & ~0xFFFF) | (int)((uint)editLayoutAndFlags >> 16);

			b_value156 = m_stream.ReadBoolean();
		}

		public override void Encode()
		{
			base.Encode();

			// Each number carries a value in its low half, with a sign bit, and half of the flags in its high half.
			m_stream.WriteInt((i_antihackFlags & ~0xFFFF) | (i_mode < 0 ? -i_mode | 0x8000 : i_mode));
			m_stream.WriteInt((i_antihackFlags << 16) | (i_editLayout < 0 ? -i_editLayout | 0x8000 : i_editLayout));

			m_stream.WriteBoolean(b_value156);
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

			i_mode = 0;
			i_editLayout = 0;
			i_antihackFlags = 0;
			b_value156 = false;
		}

		public int GetMode()
		{
			return i_mode;
		}

		public void SetMode(int value)
		{
			i_mode = value;
		}

		public int GetEditLayout()
		{
			return i_editLayout;
		}

		public void SetEditLayout(int value)
		{
			i_editLayout = value;
		}

		public int GetAntihackFlags()
		{
			return i_antihackFlags;
		}

		public void SetAntihackFlags(int value)
		{
			i_antihackFlags = value;
		}

		public bool GetValue156()
		{
			return b_value156;
		}

		public void SetValue156(bool value)
		{
			b_value156 = value;
		}
	}
}