using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Alliance.War.Event
{
	public class BattleReportWarStreamEntry : WarStreamEntry
	{
		private LogicLong m_attackerAllianceId;
		private LogicLong m_attackerAvatarId;
		private LogicLong m_defenderAllianceId;
		private LogicLong m_defenderAvatarId;
		private string s_value56;
		private string s_defenderName;
		private int i_stars;
		private int i_newStars;
		private int i_destructionPercentage;
		private int i_duration;
		private int i_majorVersion;
		private int i_minorVersion;
		private int i_contentVersion;
		private int i_replayShardId;
		private LogicLong m_replayId;
		private int i_value132;

		public BattleReportWarStreamEntry()
		{
			s_value56 = string.Empty;
			s_defenderName = string.Empty;
			i_replayShardId = -1;
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_attackerAllianceId = stream.ReadLong();
			m_attackerAvatarId = stream.ReadLong();
			m_defenderAllianceId = stream.ReadLong();
			m_defenderAvatarId = stream.ReadLong();
			s_value56 = stream.ReadString(900000) ?? string.Empty;
			s_defenderName = stream.ReadString(900000) ?? string.Empty;
			i_stars = stream.ReadInt();
			i_newStars = stream.ReadInt();
			i_destructionPercentage = stream.ReadInt();
			i_duration = stream.ReadInt();
			i_majorVersion = stream.ReadInt();
			i_minorVersion = stream.ReadInt();
			i_contentVersion = stream.ReadInt();

			m_replayId = null;

			if (stream.ReadBoolean())
			{
				i_replayShardId = stream.ReadInt();
				m_replayId = stream.ReadLong();
			}

			i_value132 = stream.ReadInt();
		}

		public override void Encode(ByteStream stream)
		{
			base.Encode(stream);

			stream.WriteLong(m_attackerAllianceId);
			stream.WriteLong(m_attackerAvatarId);
			stream.WriteLong(m_defenderAllianceId);
			stream.WriteLong(m_defenderAvatarId);
			stream.WriteString(s_value56);
			stream.WriteString(s_defenderName);
			stream.WriteInt(i_stars);
			stream.WriteInt(i_newStars);
			stream.WriteInt(i_destructionPercentage);
			stream.WriteInt(i_duration);
			stream.WriteInt(i_majorVersion);
			stream.WriteInt(i_minorVersion);
			stream.WriteInt(i_contentVersion);

			if (m_replayId != null)
			{
				stream.WriteBoolean(true);
				stream.WriteInt(i_replayShardId);
				stream.WriteLong(m_replayId);
			}
			else
			{
				stream.WriteBoolean(false);
			}

			stream.WriteInt(i_value132);
		}

		public override void Destruct()
		{
			base.Destruct();

			m_attackerAllianceId = null;
			m_attackerAvatarId = null;
			m_defenderAllianceId = null;
			m_defenderAvatarId = null;
			s_value56 = string.Empty;
			s_defenderName = string.Empty;
			i_stars = 0;
			i_newStars = 0;
			i_destructionPercentage = 0;
			i_duration = 0;
			i_majorVersion = 0;
			i_minorVersion = 0;
			i_contentVersion = 0;
			i_replayShardId = -1;
			m_replayId = null;
			i_value132 = 0;
		}

		public LogicLong GetAttackerAllianceId()
		{
			return m_attackerAllianceId;
		}

		public void SetAttackerAllianceId(LogicLong value)
		{
			m_attackerAllianceId = value;
		}

		public LogicLong GetAttackerAvatarId()
		{
			return m_attackerAvatarId;
		}

		public void SetAttackerAvatarId(LogicLong value)
		{
			m_attackerAvatarId = value;
		}

		public LogicLong GetDefenderAllianceId()
		{
			return m_defenderAllianceId;
		}

		public void SetDefenderAllianceId(LogicLong value)
		{
			m_defenderAllianceId = value;
		}

		public LogicLong GetDefenderAvatarId()
		{
			return m_defenderAvatarId;
		}

		public void SetDefenderAvatarId(LogicLong value)
		{
			m_defenderAvatarId = value;
		}

		public void SetValue56(string value) => s_value56 = value;

		public string GetDefenderName()
		{
			return s_defenderName;
		}

		public void SetDefenderName(string value)
		{
			s_defenderName = value;
		}

		public int GetStars()
		{
			return i_stars;
		}

		public void SetStars(int value)
		{
			i_stars = value;
		}

		public int GetNewStars()
		{
			return i_newStars;
		}

		public void SetNewStars(int value)
		{
			i_newStars = value;
		}

		public int GetDestructionPercentage()
		{
			return i_destructionPercentage;
		}

		public void SetDestructionPercentage(int value)
		{
			i_destructionPercentage = value;
		}

		public int GetDuration()
		{
			return i_duration;
		}

		public void SetDuration(int value)
		{
			i_duration = value;
		}

		public int GetMajorVersion()
		{
			return i_majorVersion;
		}

		public void SetMajorVersion(int value)
		{
			i_majorVersion = value;
		}

		public int GetMinorVersion()
		{
			return i_minorVersion;
		}

		public void SetMinorVersion(int value)
		{
			i_minorVersion = value;
		}

		public int GetContentVersion()
		{
			return i_contentVersion;
		}

		public void SetContentVersion(int value)
		{
			i_contentVersion = value;
		}

		public int GetReplayShardId()
		{
			return i_replayShardId;
		}

		public void SetReplayShardId(int value)
		{
			i_replayShardId = value;
		}

		public LogicLong GetReplayId()
		{
			return m_replayId;
		}

		public void SetReplayId(LogicLong value)
		{
			m_replayId = value;
		}

		public void SetValue132(int value) => i_value132 = value;

		public override int GetWarStreamEntryType()
		{
			return WarStreamEntry.WAR_STREAM_ENTRY_TYPE_BATTLE_REPORT;
		}
	}
}