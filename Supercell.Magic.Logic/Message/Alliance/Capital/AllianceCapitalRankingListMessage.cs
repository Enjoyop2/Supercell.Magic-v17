using Supercell.Magic.Logic.Message.Scoring;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Message;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
	/// <summary>v17.360.13 AllianceCapitalRankingListMessage (0x100dc9b00 / 0x100dc9be0).</summary>
	public sealed class AllianceCapitalRankingListMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 23784;

		private bool b_value152;

		private LogicArrayList<AllianceRankingEntry> m_allianceCapitalRankingList;

		public AllianceCapitalRankingListMessage() : base(0) { }

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 66;

		public bool GetValue152() => b_value152;

		public void SetValue152(bool value) => b_value152 = value;

		public LogicArrayList<AllianceRankingEntry> GetAllianceCapitalRankingList() => m_allianceCapitalRankingList;

		public void SetAllianceCapitalRankingList(LogicArrayList<AllianceRankingEntry> value) => m_allianceCapitalRankingList = value;

		public override void Decode()
		{
			base.Decode();
			b_value152 = m_stream.ReadBoolean();
			m_allianceCapitalRankingList = null;
			if (m_stream.ReadBoolean())
			{
				int count = m_stream.ReadVInt();
				if (count > 1024)
					Debugger.Error("Too many items in array decode.");
				m_allianceCapitalRankingList = new LogicArrayList<AllianceRankingEntry>();
				for (int i = 0; i < count; i++)
				{
					AllianceRankingEntry item = null;
					if (m_stream.ReadBoolean())
					{
						item = new AllianceRankingEntry();
						item.Decode(m_stream);
					}
					m_allianceCapitalRankingList.Add(item);
				}
			}
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteBoolean(b_value152);
			m_stream.WriteBoolean(m_allianceCapitalRankingList != null);
			if (m_allianceCapitalRankingList != null)
			{
				m_stream.WriteVInt(m_allianceCapitalRankingList.Size());
				for (int i = 0; i < m_allianceCapitalRankingList.Size(); i++)
				{
					m_stream.WriteBoolean(m_allianceCapitalRankingList[i] != null);
					m_allianceCapitalRankingList[i]?.Encode(m_stream);
				}
			}
		}
	}
}