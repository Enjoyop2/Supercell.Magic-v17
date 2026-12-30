using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Avatar.Stream
{
	public class BuilderBaseBattleReportStreamEntry : AvatarStreamEntry
	{
		private int i_replayShardId;
		private string s_value136;
		private int i_value52;
		private LogicLong m_value64;
		private int i_value120;
		private string s_value72;
		private int i_value92;
		private LogicLong m_value56;
		private string s_value128;
		private int i_value80;
		private int i_value116;
		private int i_value88;
		private int i_value112;
		private LogicLong m_replayId;
		private int i_value84;
		private readonly AvatarStreamEntryType m_streamEntryType;

		public BuilderBaseBattleReportStreamEntry(AvatarStreamEntryType streamEntryType)
		{
			m_streamEntryType = streamEntryType;
			i_replayShardId = -1;
			i_value52 = 1;
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			i_replayShardId = stream.ReadVInt();
			s_value136 = stream.ReadString(900000);
			i_value52 = stream.ReadVInt();

			if (stream.ReadBoolean())
			{
				m_value64 = stream.ReadLong();
			}

			i_value120 = stream.ReadVInt();
			s_value72 = stream.ReadString(2048);
			i_value92 = stream.ReadVInt();

			if (stream.ReadBoolean())
			{
				m_value56 = stream.ReadLong();
			}

			s_value128 = stream.ReadString(900000);
			i_value80 = stream.ReadVInt();
			i_value116 = stream.ReadVInt();
			i_value88 = stream.ReadVInt();
			i_value112 = stream.ReadVInt();

			if (stream.ReadBoolean())
			{
				m_replayId = stream.ReadLong();
			}

			i_value84 = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteVInt(i_replayShardId);
			encoder.WriteString(s_value136);
			encoder.WriteVInt(i_value52);

			if (m_value64 != null)
			{
				encoder.WriteBoolean(true);
				encoder.WriteLong(m_value64);
			}
			else
			{
				encoder.WriteBoolean(false);
			}

			encoder.WriteVInt(i_value120);
			encoder.WriteString(s_value72);
			encoder.WriteVInt(i_value92);

			if (m_value56 != null)
			{
				encoder.WriteBoolean(true);
				encoder.WriteLong(m_value56);
			}
			else
			{
				encoder.WriteBoolean(false);
			}

			encoder.WriteString(s_value128);
			encoder.WriteVInt(i_value80);
			encoder.WriteVInt(i_value116);
			encoder.WriteVInt(i_value88);
			encoder.WriteVInt(i_value112);

			if (m_replayId != null)
			{
				encoder.WriteBoolean(true);
				encoder.WriteLong(m_replayId);
			}
			else
			{
				encoder.WriteBoolean(false);
			}

			encoder.WriteVInt(i_value84);
		}

		public override void Destruct()
		{
			base.Destruct();

			i_replayShardId = -1;
			s_value136 = null;
			i_value52 = 1;
			m_value64 = null;
			i_value120 = 0;
			s_value72 = null;
			i_value92 = 0;
			m_value56 = null;
			s_value128 = null;
			i_value80 = 0;
			i_value116 = 0;
			i_value88 = 0;
			i_value112 = 0;
			m_replayId = null;
			i_value84 = 0;
		}

		/// <summary>BuilderBaseBattleLogItem::startReplay (0x10031D42C) asks for the replay with this shard and id.</summary>
		public void SetReplayShardId(int value)
		{
			i_replayShardId = value;
		}

		public void SetReplayId(LogicLong value)
		{
			m_replayId = value;
		}

		public override AvatarStreamEntryType GetStreamEntryType()
		{
			return m_streamEntryType;
		}

		public override void UpdateStateFrom(AvatarStreamEntry entry)
		{
			BuilderBaseBattleReportStreamEntry battleReportEntry = (BuilderBaseBattleReportStreamEntry)entry;

			s_value128 = battleReportEntry.s_value128;
			battleReportEntry.s_value128 = null;
			i_value84 = battleReportEntry.i_value84;
			i_value88 = battleReportEntry.i_value88;
			i_value92 = battleReportEntry.i_value92;
			i_replayShardId = battleReportEntry.i_replayShardId;
			m_replayId = battleReportEntry.m_replayId;
			battleReportEntry.m_replayId = null;
			i_value112 = battleReportEntry.i_value112;
			i_value116 = battleReportEntry.i_value116;
			i_value120 = battleReportEntry.i_value120;
			i_value52 = battleReportEntry.i_value52;
		}
	}
}