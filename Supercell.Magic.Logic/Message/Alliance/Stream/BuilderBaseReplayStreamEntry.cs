using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
	public class BuilderBaseReplayStreamEntry : StreamEntry
	{
		private string m_value120;
		private string m_value152;
		private int m_replayShardId;
		private LogicLong m_replayId;
		private int m_value172;
		private string m_value136;
		private int m_value176;
		private int m_value168;
		private bool m_value112;

		public BuilderBaseReplayStreamEntry()
		{
			m_value120 = string.Empty;
			m_value152 = string.Empty;
			m_value136 = string.Empty;
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_value120 = stream.ReadStringReference(900000);
			m_value152 = stream.ReadStringReference(900000);
			m_replayShardId = stream.ReadVInt();

			if (stream.ReadBoolean())
			{
				m_replayId = stream.ReadLong();
			}

			m_value172 = stream.ReadVInt();
			m_value136 = stream.ReadStringReference(900000);
			m_value176 = stream.ReadVInt();
			m_value168 = stream.ReadVInt();
			m_value112 = stream.ReadBoolean();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteStringReference(m_value120);
			encoder.WriteStringReference(m_value152);
			encoder.WriteVInt(m_replayShardId);

			if (m_replayId != null)
			{
				encoder.WriteBoolean(true);
				encoder.WriteLong(m_replayId);
			}
			else
			{
				encoder.WriteBoolean(false);
			}

			encoder.WriteVInt(m_value172);
			encoder.WriteStringReference(m_value136);
			encoder.WriteVInt(m_value176);
			encoder.WriteVInt(m_value168);
			encoder.WriteBoolean(m_value112);
		}

		public override void Destruct()
		{
			base.Destruct();

			m_value120 = string.Empty;
			m_value152 = string.Empty;
			m_replayShardId = 0;
			m_replayId = null;
			m_value172 = 0;
			m_value136 = string.Empty;
			m_value176 = 0;
			m_value168 = 0;
			m_value112 = false;
		}

		/// <summary>v17.360.13: StreamItem::BuilderBaseReplay::init (0x10011F790) shows it as "Name".</summary>
		public void SetValue120(string value)
		{
			m_value120 = value;
		}

		/// <summary>The JSON of the LogicBattleLog. The client hides an entry without one.</summary>
		public void SetValue152(string value)
		{
			m_value152 = value;
		}

		public void SetReplayShardId(int value)
		{
			m_replayShardId = value;
		}

		public void SetReplayId(LogicLong value)
		{
			m_replayId = value;
		}

		/// <summary>The major, the minor and the content version for BattleLogItem::isReplayCompatibleWithCurrentVersion.</summary>
		public void SetVersion(int value168, int value172, int value176)
		{
			m_value168 = value168;
			m_value172 = value172;
			m_value176 = value176;
		}

		/// <summary>The text of the member who shares it.</summary>
		public void SetValue136(string value)
		{
			m_value136 = value;
		}

		/// <summary>True for the battle log of the attacker, false for the one of the defender.</summary>
		public void SetValue112(bool value)
		{
			m_value112 = value;
		}

		public override bool IsReactable()
		{
			return true;
		}

		public override StreamEntryType GetStreamEntryType()
		{
			return StreamEntryType.BUILDER_BASE_REPLAY;
		}
	}
}