using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
	public class BuilderBaseChallengeDoneStreamEntry : StreamEntry
	{
		private int i_attackState;
		private int i_stars;
		private int i_destructionPercentage;
		private string s_name2;
		private LogicLong m_replayId;
		private int i_replayShardId;
		private int i_majorVersion;
		private int i_minorVersion;
		private int i_contentVersion;
		private string s_value136;

		public BuilderBaseChallengeDoneStreamEntry()
		{
			s_name2 = string.Empty;
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			i_attackState = stream.ReadInt();
			i_stars = stream.ReadInt();
			i_destructionPercentage = stream.ReadInt();
			s_name2 = stream.ReadStringReference(900000);

			if (stream.ReadBoolean())
			{
				m_replayId = stream.ReadLong();
				i_replayShardId = stream.ReadInt();
				i_majorVersion = stream.ReadInt();
				i_minorVersion = stream.ReadInt();
				i_contentVersion = stream.ReadInt();
			}

			s_value136 = stream.ReadString(900000);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteInt(i_attackState);
			encoder.WriteInt(i_stars);
			encoder.WriteInt(i_destructionPercentage);
			encoder.WriteStringReference(s_name2);

			if (m_replayId != null)
			{
				encoder.WriteBoolean(true);
				encoder.WriteLong(m_replayId);
				encoder.WriteInt(i_replayShardId);
				encoder.WriteInt(i_majorVersion);
				encoder.WriteInt(i_minorVersion);
				encoder.WriteInt(i_contentVersion);
			}
			else
			{
				encoder.WriteBoolean(false);
			}

			encoder.WriteString(s_value136);
		}

		public override void Destruct()
		{
			base.Destruct();

			i_attackState = 0;
			i_stars = 0;
			i_destructionPercentage = 0;
			s_name2 = string.Empty;
			m_replayId = null;
			i_replayShardId = 0;
			i_majorVersion = 0;
			i_minorVersion = 0;
			i_contentVersion = 0;
			s_value136 = null;
		}

		public int GetAttackState()
		{
			return i_attackState;
		}

		public void SetAttackState(int value)
		{
			i_attackState = value;
		}

		public int GetStars()
		{
			return i_stars;
		}

		public void SetStars(int value)
		{
			i_stars = value;
		}

		public int GetDestructionPercentage()
		{
			return i_destructionPercentage;
		}

		public void SetDestructionPercentage(int value)
		{
			i_destructionPercentage = value;
		}

		public string GetName2()
		{
			return s_name2;
		}

		public void SetName2(string value)
		{
			s_name2 = value;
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
			return i_replayShardId;
		}

		public void SetReplayShardId(int value)
		{
			i_replayShardId = value;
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

		public override StreamEntryType GetStreamEntryType()
		{
			return StreamEntryType.BUILDER_BASE_CHALLENGE_DONE;
		}
	}
}