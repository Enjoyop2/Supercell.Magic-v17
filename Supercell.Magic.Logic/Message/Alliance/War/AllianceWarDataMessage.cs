using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Message.Alliance.War.Event;
using Supercell.Magic.Titan.Message;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Message.Alliance.War
{
	public class AllianceWarDataMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 29499;

		private AllianceWarHeaderData m_allianceWarHeaderData;
		private int m_stateChangeTime;
		private AllianceWarEntry m_ownAllianceWarEntry;
		private AllianceWarEntry m_opponentAllianceWarEntry;
		private int m_amountOfAttacks;
		private LogicArrayList<WarStreamEntry> m_warStreamEntries;
		private LogicData m_battleModifierData;

		public AllianceWarDataMessage() : this(0)
		{
			// AllianceWarDataMessage.
		}

		public AllianceWarDataMessage(short messageVersion) : base(messageVersion)
		{
			// AllianceWarDataMessage.
		}

		public override void Decode()
		{
			base.Decode();

			m_allianceWarHeaderData = new AllianceWarHeaderData();
			m_allianceWarHeaderData.Decode(m_stream);

			m_stateChangeTime = m_stream.ReadInt();

			m_ownAllianceWarEntry = new AllianceWarEntry();
			m_ownAllianceWarEntry.Decode(m_stream);

			if (m_stream.ReadBoolean())
			{
				m_opponentAllianceWarEntry = new AllianceWarEntry();
				m_opponentAllianceWarEntry.Decode(m_stream);
			}

			m_amountOfAttacks = m_stream.ReadVInt();

			int count = m_stream.ReadInt();

			m_warStreamEntries = null;

			if (count > -1)
			{
				m_warStreamEntries = new LogicArrayList<WarStreamEntry>(count);

				for (int i = 0; i < count; i++)
				{
					WarStreamEntry warStreamEntry = WarStreamEntryFactory.CreateWarStreamEntryByType(m_stream.ReadInt());
					warStreamEntry.Decode(m_stream);
					m_warStreamEntries.Add(warStreamEntry);
				}
			}

			m_battleModifierData = ByteStreamHelper.ReadDataReference(m_stream, LogicDataType.BATTLE_MODIFIER);
		}

		public override void Encode()
		{
			base.Encode();

			m_allianceWarHeaderData.Encode(m_stream);
			m_stream.WriteInt(m_stateChangeTime);
			m_ownAllianceWarEntry.Encode(m_stream);

			if (m_opponentAllianceWarEntry != null)
			{
				m_stream.WriteBoolean(true);
				m_opponentAllianceWarEntry.Encode(m_stream);
			}
			else
			{
				m_stream.WriteBoolean(false);
			}

			m_stream.WriteVInt(m_amountOfAttacks);

			if (m_warStreamEntries != null)
			{
				m_stream.WriteInt(m_warStreamEntries.Size());

				for (int i = 0; i < m_warStreamEntries.Size(); i++)
				{
					m_stream.WriteInt(m_warStreamEntries[i].GetWarStreamEntryType());
					m_warStreamEntries[i].Encode(m_stream);
				}
			}
			else
			{
				m_stream.WriteInt(-1);
			}

			ByteStreamHelper.WriteDataReference(m_stream, m_battleModifierData);
		}

		public override short GetMessageType()
		{
			return AllianceWarDataMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 11;
		}

		public override void Destruct()
		{
			base.Destruct();

			m_allianceWarHeaderData = null;
			m_stateChangeTime = 0;
			m_ownAllianceWarEntry = null;
			m_opponentAllianceWarEntry = null;
			m_amountOfAttacks = 0;
			m_warStreamEntries = null;
			m_battleModifierData = null;
		}

		public AllianceWarHeaderData RemoveAllianceWarHeaderData()
		{
			AllianceWarHeaderData tmp = m_allianceWarHeaderData;
			m_allianceWarHeaderData = null;
			return tmp;
		}

		public void SetAllianceWarHeaderData(AllianceWarHeaderData value)
		{
			m_allianceWarHeaderData = value;
		}

		public int GetStateChangeTime()
		{
			return m_stateChangeTime;
		}

		public void SetStateChangeTime(int value)
		{
			m_stateChangeTime = value;
		}

		public AllianceWarEntry RemoveOwnAllianceWarEntry()
		{
			AllianceWarEntry tmp = m_ownAllianceWarEntry;
			m_ownAllianceWarEntry = null;
			return tmp;
		}

		public void SetOwnAllianceWarEntry(AllianceWarEntry value)
		{
			m_ownAllianceWarEntry = value;
		}

		public AllianceWarEntry RemoveOpponentAllianceWarEntry()
		{
			AllianceWarEntry tmp = m_opponentAllianceWarEntry;
			m_opponentAllianceWarEntry = null;
			return tmp;
		}

		public void SetOpponentAllianceWarEntry(AllianceWarEntry value)
		{
			m_opponentAllianceWarEntry = value;
		}

		public int GetAmountOfAttacks()
		{
			return m_amountOfAttacks;
		}

		public void SetAmountOfAttacks(int value)
		{
			m_amountOfAttacks = value;
		}

		public LogicArrayList<WarStreamEntry> RemoveWarStreamEntries()
		{
			LogicArrayList<WarStreamEntry> tmp = m_warStreamEntries;
			m_warStreamEntries = null;
			return tmp;
		}

		public void SetWarStreamEntries(LogicArrayList<WarStreamEntry> value)
		{
			m_warStreamEntries = value;
		}

		public void SetBattleModifierData(LogicData value)
		{
			m_battleModifierData = value;
		}
	}
}