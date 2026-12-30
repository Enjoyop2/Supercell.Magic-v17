using Supercell.Magic.Titan.Message;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Message.Alliance
{
	public class AllianceFullEntryUpdateMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 22767;

		private string m_description;
		private AllianceWarHeaderList m_allianceWarHeaderList;
		private AllianceHeaderEntry m_allianceHeaderEntry;
		private bool m_value208;
		private AllianceCapitalInfo m_allianceCapitalInfo;
		private AllianceNotice m_allianceNotice;
		private LogicArrayList<AllianceEventProgress> m_allianceEventProgressList;

		public AllianceFullEntryUpdateMessage() : this(0)
		{
			// AllianceFullEntryUpdateMessage.
		}

		public AllianceFullEntryUpdateMessage(short messageVersion) : base(messageVersion)
		{
			m_description = string.Empty;
			m_allianceWarHeaderList = new AllianceWarHeaderList();
		}

		public override void Decode()
		{
			base.Decode();

			m_description = m_stream.ReadStringReference(1000);

			m_allianceWarHeaderList = new AllianceWarHeaderList();
			m_allianceWarHeaderList.Decode(m_stream);

			m_allianceHeaderEntry = new AllianceHeaderEntry();
			m_allianceHeaderEntry.Decode(m_stream);

			m_value208 = m_stream.ReadBoolean();

			if (m_stream.ReadBoolean())
			{
				m_allianceCapitalInfo = new AllianceCapitalInfo();
				m_allianceCapitalInfo.Decode(m_stream);
			}

			if (m_stream.ReadBoolean())
			{
				m_allianceNotice = new AllianceNotice();
				m_allianceNotice.Decode(m_stream);
			}

			int count = m_stream.ReadInt();

			if (count > -1)
			{
				m_allianceEventProgressList = new LogicArrayList<AllianceEventProgress>(count);

				for (int i = 0; i < count; i++)
				{
					AllianceEventProgress allianceEventProgress = new AllianceEventProgress();
					allianceEventProgress.Decode(m_stream);
					m_allianceEventProgressList.Add(allianceEventProgress);
				}
			}
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteStringReference(m_description);
			m_allianceWarHeaderList.Encode(m_stream);
			m_allianceHeaderEntry.Encode(m_stream);
			m_stream.WriteBoolean(m_value208);

			if (m_allianceCapitalInfo != null)
			{
				m_stream.WriteBoolean(true);
				m_allianceCapitalInfo.Encode(m_stream);
			}
			else
			{
				m_stream.WriteBoolean(false);
			}

			if (m_allianceNotice != null)
			{
				m_stream.WriteBoolean(true);
				m_allianceNotice.Encode(m_stream);
			}
			else
			{
				m_stream.WriteBoolean(false);
			}

			if (m_allianceEventProgressList != null)
			{
				m_stream.WriteInt(m_allianceEventProgressList.Size());

				for (int i = 0; i < m_allianceEventProgressList.Size(); i++)
				{
					m_allianceEventProgressList[i].Encode(m_stream);
				}
			}
			else
			{
				m_stream.WriteInt(-1);
			}
		}

		public override short GetMessageType()
		{
			return AllianceFullEntryUpdateMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 11;
		}

		public override void Destruct()
		{
			base.Destruct();

			m_description = string.Empty;
			m_allianceWarHeaderList = new AllianceWarHeaderList();
			m_allianceHeaderEntry = null;
			m_value208 = false;
			m_allianceCapitalInfo = null;
			m_allianceNotice = null;
			m_allianceEventProgressList = null;
		}

		public string GetDescription()
		{
			return m_description;
		}

		public void SetDescription(string value)
		{
			m_description = value;
		}

		public AllianceWarHeaderList GetAllianceWarHeaderList()
		{
			return m_allianceWarHeaderList;
		}

		public AllianceHeaderEntry GetAllianceHeaderEntry()
		{
			return m_allianceHeaderEntry;
		}

		public AllianceHeaderEntry RemoveAllianceHeaderEntry()
		{
			AllianceHeaderEntry tmp = m_allianceHeaderEntry;
			m_allianceHeaderEntry = null;
			return tmp;
		}

		public void SetAllianceHeaderEntry(AllianceHeaderEntry value)
		{
			m_allianceHeaderEntry = value;
		}

		public AllianceCapitalInfo GetAllianceCapitalInfo()
		{
			return m_allianceCapitalInfo;
		}

		public void SetAllianceCapitalInfo(AllianceCapitalInfo value)
		{
			m_allianceCapitalInfo = value;
		}

		public AllianceNotice GetAllianceNotice()
		{
			return m_allianceNotice;
		}

		public void SetAllianceNotice(AllianceNotice value)
		{
			m_allianceNotice = value;
		}

		public LogicArrayList<AllianceEventProgress> GetAllianceEventProgressList()
		{
			return m_allianceEventProgressList;
		}

		public void SetAllianceEventProgressList(LogicArrayList<AllianceEventProgress> value)
		{
			m_allianceEventProgressList = value;
		}
	}
}