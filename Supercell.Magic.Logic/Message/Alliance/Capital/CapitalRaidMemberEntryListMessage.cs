using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Message;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
	/// <summary>v17.360.13 CapitalRaidMemberEntryListMessage (0x100d31de0 / 0x100d31ea4).</summary>
	public sealed class CapitalRaidMemberEntryListMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 24956;

		private LogicArrayList<CapitalRaidMemberEntry> m_memberEntryList;

		public CapitalRaidMemberEntryListMessage() : base(0) { }

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 11;

		public LogicArrayList<CapitalRaidMemberEntry> GetMemberEntryList() => m_memberEntryList;

		public void SetMemberEntryList(LogicArrayList<CapitalRaidMemberEntry> value) => m_memberEntryList = value;

		public override void Decode()
		{
			base.Decode();
			m_memberEntryList = null;
			if (m_stream.ReadBoolean())
			{
				int count = m_stream.ReadVInt();
				if (count > 50)
					Debugger.Error("Too many items in array decode.");
				m_memberEntryList = new LogicArrayList<CapitalRaidMemberEntry>();
				for (int i = 0; i < count; i++)
				{
					CapitalRaidMemberEntry item = null;
					if (m_stream.ReadBoolean())
					{
						item = new CapitalRaidMemberEntry();
						item.Decode(m_stream);
					}
					m_memberEntryList.Add(item);
				}
			}
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteBoolean(m_memberEntryList != null);
			if (m_memberEntryList != null)
			{
				m_stream.WriteVInt(m_memberEntryList.Size());
				for (int i = 0; i < m_memberEntryList.Size(); i++)
				{
					m_stream.WriteBoolean(m_memberEntryList[i] != null);
					m_memberEntryList[i]?.Encode(m_stream);
				}
			}
		}
	}
}