using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Avatar.Stream
{
	public class LegendBattleStreamEntry : AvatarStreamEntry
	{
		private int i_state;
		private int i_tournamentId;
		private int i_dayNumber;
		private string s_battleLogJSON;
		private string s_replayJSON;
		private int i_majorVersion;
		private int i_minorVersion;
		private int i_contentVersion;
		private string s_allianceName;
		private int i_replayShardId;
		private LogicLong m_replayId;
		private readonly AvatarStreamEntryType m_streamEntryType;

		public LegendBattleStreamEntry(AvatarStreamEntryType streamEntryType)
		{
			m_streamEntryType = streamEntryType;
			i_tournamentId = -1;
			i_dayNumber = -1;
			s_allianceName = string.Empty;
			i_replayShardId = -1;
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			i_state = stream.ReadInt();
			i_tournamentId = stream.ReadInt();
			i_dayNumber = stream.ReadInt();
			s_battleLogJSON = stream.ReadString(900000);
			i_majorVersion = stream.ReadInt();
			i_minorVersion = stream.ReadInt();
			i_contentVersion = stream.ReadInt();
			s_allianceName = stream.ReadStringReference(900000);

			if (stream.ReadBoolean())
			{
				i_replayShardId = stream.ReadInt();
				m_replayId = stream.ReadLong();
			}
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteInt(i_state);
			encoder.WriteInt(i_tournamentId);
			encoder.WriteInt(i_dayNumber);
			encoder.WriteString(s_battleLogJSON);
			encoder.WriteInt(i_majorVersion);
			encoder.WriteInt(i_minorVersion);
			encoder.WriteInt(i_contentVersion);
			encoder.WriteStringReference(s_allianceName);

			if (m_replayId != null)
			{
				encoder.WriteBoolean(true);
				encoder.WriteInt(i_replayShardId);
				encoder.WriteLong(m_replayId);
			}
			else
			{
				encoder.WriteBoolean(false);
			}
		}

		public override void Destruct()
		{
			base.Destruct();

			i_state = 0;
			i_tournamentId = -1;
			i_dayNumber = -1;
			s_battleLogJSON = null;
			s_replayJSON = null;
			i_majorVersion = 0;
			i_minorVersion = 0;
			i_contentVersion = 0;
			s_allianceName = string.Empty;
			i_replayShardId = -1;
			m_replayId = null;
		}

		public int GetState()
		{
			return i_state;
		}

		public int GetTournamentId()
		{
			return i_tournamentId;
		}

		public int GetDayNumber()
		{
			return i_dayNumber;
		}

		public string GetBattleLogJSON()
		{
			return s_battleLogJSON;
		}

		public string GetReplayJSON()
		{
			return s_replayJSON;
		}

		public int GetMajorVersion()
		{
			return i_majorVersion;
		}

		public int GetMinorVersion()
		{
			return i_minorVersion;
		}

		public int GetContentVersion()
		{
			return i_contentVersion;
		}

		public string GetAllianceName()
		{
			return s_allianceName;
		}

		public int GetReplayShardId()
		{
			return i_replayShardId;
		}

		public LogicLong GetReplayId()
		{
			return m_replayId;
		}

		public override AvatarStreamEntryType GetStreamEntryType()
		{
			return m_streamEntryType;
		}

		public override void UpdateStateFrom(AvatarStreamEntry entry)
		{
			if (entry.GetStreamEntryType() == AvatarStreamEntryType.LEGEND_DEFENDER_BATTLE || entry.GetStreamEntryType() == AvatarStreamEntryType.LEGEND_ATTACKER_BATTLE)
			{
				LegendBattleStreamEntry legendBattleEntry = (LegendBattleStreamEntry)entry;

				i_state = legendBattleEntry.i_state;
				i_replayShardId = legendBattleEntry.m_replayId != null ? legendBattleEntry.i_replayShardId : -1;
				m_replayId = legendBattleEntry.m_replayId?.Clone();
				s_battleLogJSON = legendBattleEntry.s_battleLogJSON;
				i_majorVersion = legendBattleEntry.i_majorVersion;
				i_minorVersion = legendBattleEntry.i_minorVersion;
				i_contentVersion = legendBattleEntry.i_contentVersion;
			}
		}
	}
}