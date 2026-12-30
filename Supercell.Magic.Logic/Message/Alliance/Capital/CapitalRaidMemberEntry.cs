using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
	/// <summary>v17.360.13 CapitalRaidMemberEntry (0x100d30898 / 0x100d30a24).</summary>
	public sealed class CapitalRaidMemberEntry
	{
		private int i_value44;
		private string m_value16 = string.Empty;
		private LogicLong m_value0;
		private LogicArrayList<CapitalRaidAttackReplayEntry> m_value48;
		private int i_value32;
		private int i_value36;
		private int i_value40;
		private LogicLong m_value8;

		public int GetValue44() => i_value44;

		public void SetValue44(int value) => i_value44 = value;

		public string GetValue16() => m_value16;

		public void SetValue16(string value) => m_value16 = value;

		public LogicLong GetValue0() => m_value0;

		public void SetValue0(LogicLong value) => m_value0 = value;

		public LogicArrayList<CapitalRaidAttackReplayEntry> GetValue48() => m_value48;

		public void SetValue48(LogicArrayList<CapitalRaidAttackReplayEntry> value) => m_value48 = value;

		public int GetValue32() => i_value32;

		public void SetValue32(int value) => i_value32 = value;

		public int GetValue36() => i_value36;

		public void SetValue36(int value) => i_value36 = value;

		public int GetValue40() => i_value40;

		public void SetValue40(int value) => i_value40 = value;

		public LogicLong GetValue8() => m_value8;

		public void SetValue8(LogicLong value) => m_value8 = value;

		public void Decode(ByteStream stream)
		{
			i_value44 = stream.ReadVInt();
			m_value16 = stream.ReadStringReference(900000);
			m_value0 = stream.ReadBoolean() ? stream.ReadLong() : null;
			m_value48 = null;
			if (stream.ReadBoolean())
			{
				int count = stream.ReadVInt();
				if (count > 20)
					Debugger.Error("Too many items in array decode.");
				m_value48 = new LogicArrayList<CapitalRaidAttackReplayEntry>();
				for (int i = 0; i < count; i++)
				{
					CapitalRaidAttackReplayEntry item = null;
					if (stream.ReadBoolean())
					{
						item = new CapitalRaidAttackReplayEntry();
						item.Decode(stream);
					}
					m_value48.Add(item);
				}
			}
			i_value32 = stream.ReadVInt();
			i_value36 = stream.ReadVInt();
			i_value40 = stream.ReadVInt();
			m_value8 = stream.ReadBoolean() ? stream.ReadLong() : null;
		}

		public void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteVInt(i_value44);
			encoder.WriteStringReference(m_value16);
			encoder.WriteBoolean(m_value0 != null);
			if (m_value0 != null)
				encoder.WriteLong(m_value0);
			encoder.WriteBoolean(m_value48 != null);
			if (m_value48 != null)
			{
				encoder.WriteVInt(m_value48.Size());
				for (int i = 0; i < m_value48.Size(); i++)
				{
					encoder.WriteBoolean(m_value48[i] != null);
					m_value48[i]?.Encode(encoder);
				}
			}
			encoder.WriteVInt(i_value32);
			encoder.WriteVInt(i_value36);
			encoder.WriteVInt(i_value40);
			encoder.WriteBoolean(m_value8 != null);
			if (m_value8 != null)
				encoder.WriteLong(m_value8);
		}
	}
}