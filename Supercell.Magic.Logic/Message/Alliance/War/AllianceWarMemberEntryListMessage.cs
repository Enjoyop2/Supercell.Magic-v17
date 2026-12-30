using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Message.Alliance.War
{
	/// <summary>Game.i64 encode/decode at 0x100ccb744 / 0x100ccb7cc.</summary>
	public sealed class AllianceWarMemberEntryListMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 25610;

		private LogicArrayList<AllianceWarMemberEntry> m_allianceWarMemberEntryList;

		public AllianceWarMemberEntryListMessage() : base(0)
		{
		}

		public override void Decode()
		{
			base.Decode();

			int count = m_stream.ReadInt();

			if (count >= 1000)
			{
				Debugger.Error("Too many entries for alliance war member entry list message");
			}

			m_allianceWarMemberEntryList = null;

			if (count >= 0)
			{
				m_allianceWarMemberEntryList = new LogicArrayList<AllianceWarMemberEntry>(count);

				for (int i = 0; i < count; i++)
				{
					AllianceWarMemberEntry entry = new AllianceWarMemberEntry();
					entry.Decode(m_stream);
					m_allianceWarMemberEntryList.Add(entry);
				}
			}
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteInt(m_allianceWarMemberEntryList?.Size() ?? -1);

			if (m_allianceWarMemberEntryList != null)
			{
				for (int i = 0; i < m_allianceWarMemberEntryList.Size(); i++)
				{
					m_allianceWarMemberEntryList[i].Encode(m_stream);
				}
			}
		}

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 25;

		public override void Destruct()
		{
			base.Destruct();

			m_allianceWarMemberEntryList = null;
		}

		public LogicLong GetWarId() => m_allianceWarMemberEntryList?.Size() > 0 ? m_allianceWarMemberEntryList[0].GetWarId() : null;

		public LogicArrayList<AllianceWarMemberEntry> RemoveAllianceWarMemberEntryList()
		{
			LogicArrayList<AllianceWarMemberEntry> value = m_allianceWarMemberEntryList;
			m_allianceWarMemberEntryList = null;
			return value;
		}

		public void SetAllianceWarMemberEntryList(LogicArrayList<AllianceWarMemberEntry> value) => m_allianceWarMemberEntryList = value;
	}
}