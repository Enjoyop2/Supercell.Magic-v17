using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
	public class BuilderBaseReplayStreamEntry : StreamEntry
	{
		private string s_value120;
		private string s_value152;
		private int i_replayShardId;
		private LogicLong m_replayId;
		private int i_value172;
		private string s_value136;
		private int i_value176;
		private int i_value168;
		private bool b_value112;

		public BuilderBaseReplayStreamEntry()
		{
			s_value120 = string.Empty;
			s_value152 = string.Empty;
			s_value136 = string.Empty;
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			s_value120 = stream.ReadStringReference(900000);
			s_value152 = stream.ReadStringReference(900000);
			i_replayShardId = stream.ReadVInt();

			if (stream.ReadBoolean())
			{
				m_replayId = stream.ReadLong();
			}

			i_value172 = stream.ReadVInt();
			s_value136 = stream.ReadStringReference(900000);
			i_value176 = stream.ReadVInt();
			i_value168 = stream.ReadVInt();
			b_value112 = stream.ReadBoolean();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteStringReference(s_value120);
			encoder.WriteStringReference(s_value152);
			encoder.WriteVInt(i_replayShardId);

			if (m_replayId != null)
			{
				encoder.WriteBoolean(true);
				encoder.WriteLong(m_replayId);
			}
			else
			{
				encoder.WriteBoolean(false);
			}

			encoder.WriteVInt(i_value172);
			encoder.WriteStringReference(s_value136);
			encoder.WriteVInt(i_value176);
			encoder.WriteVInt(i_value168);
			encoder.WriteBoolean(b_value112);
		}

		public override void Destruct()
		{
			base.Destruct();

			s_value120 = string.Empty;
			s_value152 = string.Empty;
			i_replayShardId = 0;
			m_replayId = null;
			i_value172 = 0;
			s_value136 = string.Empty;
			i_value176 = 0;
			i_value168 = 0;
			b_value112 = false;
		}

		/// <summary>v17.360.13: StreamItem::BuilderBaseReplay::init (0x10011F790) shows it as "Name".</summary>
		public void SetValue120(string value)
		{
			s_value120 = value;
		}

		/// <summary>The JSON of the LogicBattleLog. The client hides an entry without one.</summary>
		public void SetValue152(string value)
		{
			s_value152 = value;
		}

		public void SetReplayShardId(int value)
		{
			i_replayShardId = value;
		}

		public void SetReplayId(LogicLong value)
		{
			m_replayId = value;
		}

		/// <summary>The major, the minor and the content version for BattleLogItem::isReplayCompatibleWithCurrentVersion.</summary>
		public void SetVersion(int value168, int value172, int value176)
		{
			i_value168 = value168;
			i_value172 = value172;
			i_value176 = value176;
		}

		/// <summary>The text of the member who shares it.</summary>
		public void SetValue136(string value)
		{
			s_value136 = value;
		}

		/// <summary>True for the battle log of the attacker, false for the one of the defender.</summary>
		public void SetValue112(bool value)
		{
			b_value112 = value;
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