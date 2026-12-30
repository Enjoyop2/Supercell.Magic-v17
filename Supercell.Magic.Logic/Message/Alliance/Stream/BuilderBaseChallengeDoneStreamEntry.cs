using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
	public class BuilderBaseChallengeDoneStreamEntry : StreamEntry
	{
		private int m_attackState;
		private int m_stars;
		private int m_destructionPercentage;
		private string m_name2;
		private LogicLong m_replayId;
		private int m_replayShardId;
		private int m_majorVersion;
		private int m_minorVersion;
		private int m_contentVersion;
		private string m_value136;

		public BuilderBaseChallengeDoneStreamEntry()
		{
			m_name2 = string.Empty;
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_attackState = stream.ReadInt();
			m_stars = stream.ReadInt();
			m_destructionPercentage = stream.ReadInt();
			m_name2 = stream.ReadStringReference(900000);

			if (stream.ReadBoolean())
			{
				m_replayId = stream.ReadLong();
				m_replayShardId = stream.ReadInt();
				m_majorVersion = stream.ReadInt();
				m_minorVersion = stream.ReadInt();
				m_contentVersion = stream.ReadInt();
			}

			m_value136 = stream.ReadString(900000);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteInt(m_attackState);
			encoder.WriteInt(m_stars);
			encoder.WriteInt(m_destructionPercentage);
			encoder.WriteStringReference(m_name2);

			if (m_replayId != null)
			{
				encoder.WriteBoolean(true);
				encoder.WriteLong(m_replayId);
				encoder.WriteInt(m_replayShardId);
				encoder.WriteInt(m_majorVersion);
				encoder.WriteInt(m_minorVersion);
				encoder.WriteInt(m_contentVersion);
			}
			else
			{
				encoder.WriteBoolean(false);
			}

			encoder.WriteString(m_value136);
		}

		public override void Destruct()
		{
			base.Destruct();

			m_attackState = 0;
			m_stars = 0;
			m_destructionPercentage = 0;
			m_name2 = string.Empty;
			m_replayId = null;
			m_replayShardId = 0;
			m_majorVersion = 0;
			m_minorVersion = 0;
			m_contentVersion = 0;
			m_value136 = null;
		}

		public int GetAttackState()
		{
			return m_attackState;
		}

		public void SetAttackState(int value)
		{
			m_attackState = value;
		}

		public int GetStars()
		{
			return m_stars;
		}

		public void SetStars(int value)
		{
			m_stars = value;
		}

		public int GetDestructionPercentage()
		{
			return m_destructionPercentage;
		}

		public void SetDestructionPercentage(int value)
		{
			m_destructionPercentage = value;
		}

		public string GetName2()
		{
			return m_name2;
		}

		public void SetName2(string value)
		{
			m_name2 = value;
		}

		public LogicLong GetReplayId()
		{
			return m_replayId;
		}

		public void SetReplayId(LogicLong value)
		{
			m_replayId = value;
		}

		public int GetReplayShardId()
		{
			return m_replayShardId;
		}

		public void SetReplayShardId(int value)
		{
			m_replayShardId = value;
		}

		public int GetMajorVersion()
		{
			return m_majorVersion;
		}

		public void SetMajorVersion(int value)
		{
			m_majorVersion = value;
		}

		public int GetMinorVersion()
		{
			return m_minorVersion;
		}

		public void SetMinorVersion(int value)
		{
			m_minorVersion = value;
		}

		public int GetContentVersion()
		{
			return m_contentVersion;
		}

		public void SetContentVersion(int value)
		{
			m_contentVersion = value;
		}

		public override StreamEntryType GetStreamEntryType()
		{
			return StreamEntryType.BUILDER_BASE_CHALLENGE_DONE;
		}
	}
}