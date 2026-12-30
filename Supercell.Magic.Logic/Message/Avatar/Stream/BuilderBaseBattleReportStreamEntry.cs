using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Avatar.Stream
{
	public class BuilderBaseBattleReportStreamEntry : AvatarStreamEntry
	{
		private int m_replayShardId;
		private string m_value136;
		private int m_value52;
		private LogicLong m_value64;
		private int m_value120;
		private string m_value72;
		private int m_value92;
		private LogicLong m_value56;
		private string m_value128;
		private int m_value80;
		private int m_value116;
		private int m_value88;
		private int m_value112;
		private LogicLong m_replayId;
		private int m_value84;
		private readonly AvatarStreamEntryType m_streamEntryType;

		public BuilderBaseBattleReportStreamEntry(AvatarStreamEntryType streamEntryType)
		{
			m_streamEntryType = streamEntryType;
			m_replayShardId = -1;
			m_value52 = 1;
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_replayShardId = stream.ReadVInt();
			m_value136 = stream.ReadString(900000);
			m_value52 = stream.ReadVInt();

			if (stream.ReadBoolean())
			{
				m_value64 = stream.ReadLong();
			}

			m_value120 = stream.ReadVInt();
			m_value72 = stream.ReadString(2048);
			m_value92 = stream.ReadVInt();

			if (stream.ReadBoolean())
			{
				m_value56 = stream.ReadLong();
			}

			m_value128 = stream.ReadString(900000);
			m_value80 = stream.ReadVInt();
			m_value116 = stream.ReadVInt();
			m_value88 = stream.ReadVInt();
			m_value112 = stream.ReadVInt();

			if (stream.ReadBoolean())
			{
				m_replayId = stream.ReadLong();
			}

			m_value84 = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteVInt(m_replayShardId);
			encoder.WriteString(m_value136);
			encoder.WriteVInt(m_value52);

			if (m_value64 != null)
			{
				encoder.WriteBoolean(true);
				encoder.WriteLong(m_value64);
			}
			else
			{
				encoder.WriteBoolean(false);
			}

			encoder.WriteVInt(m_value120);
			encoder.WriteString(m_value72);
			encoder.WriteVInt(m_value92);

			if (m_value56 != null)
			{
				encoder.WriteBoolean(true);
				encoder.WriteLong(m_value56);
			}
			else
			{
				encoder.WriteBoolean(false);
			}

			encoder.WriteString(m_value128);
			encoder.WriteVInt(m_value80);
			encoder.WriteVInt(m_value116);
			encoder.WriteVInt(m_value88);
			encoder.WriteVInt(m_value112);

			if (m_replayId != null)
			{
				encoder.WriteBoolean(true);
				encoder.WriteLong(m_replayId);
			}
			else
			{
				encoder.WriteBoolean(false);
			}

			encoder.WriteVInt(m_value84);
		}

		public override void Destruct()
		{
			base.Destruct();

			m_replayShardId = -1;
			m_value136 = null;
			m_value52 = 1;
			m_value64 = null;
			m_value120 = 0;
			m_value72 = null;
			m_value92 = 0;
			m_value56 = null;
			m_value128 = null;
			m_value80 = 0;
			m_value116 = 0;
			m_value88 = 0;
			m_value112 = 0;
			m_replayId = null;
			m_value84 = 0;
		}

		/// <summary>BuilderBaseBattleLogItem::startReplay (0x10031D42C) asks for the replay with this shard and id.</summary>
		public void SetReplayShardId(int value)
		{
			m_replayShardId = value;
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

			m_value128 = battleReportEntry.m_value128;
			battleReportEntry.m_value128 = null;
			m_value84 = battleReportEntry.m_value84;
			m_value88 = battleReportEntry.m_value88;
			m_value92 = battleReportEntry.m_value92;
			m_replayShardId = battleReportEntry.m_replayShardId;
			m_replayId = battleReportEntry.m_replayId;
			battleReportEntry.m_replayId = null;
			m_value112 = battleReportEntry.m_value112;
			m_value116 = battleReportEntry.m_value116;
			m_value120 = battleReportEntry.m_value120;
			m_value52 = battleReportEntry.m_value52;
		}
	}
}