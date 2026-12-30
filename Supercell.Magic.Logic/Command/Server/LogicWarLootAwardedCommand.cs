using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Command.Server
{
	public class LogicWarLootAwardedCommand : LogicServerCommand
	{
		private LogicLong m_warInstanceId;

		private int m_goldCount;
		private int m_elixirCount;
		private int m_darkElixirCount;
		private int m_commonOreCount;
		private int m_rareOreCount;
		private int m_epicOreCount;
		private int m_arrangedWar;

		public void SetWarInstanceId(LogicLong value) => m_warInstanceId = value;

		public void SetGoldCount(int value) => m_goldCount = value;

		public void SetElixirCount(int value) => m_elixirCount = value;

		public void SetDarkElixirCount(int value) => m_darkElixirCount = value;

		public void SetCommonOreCount(int value) => m_commonOreCount = value;

		public void SetRareOreCount(int value) => m_rareOreCount = value;

		public void SetEpicOreCount(int value) => m_epicOreCount = value;

		public void SetArrangedWar(int value) => m_arrangedWar = value;

		public override void Decode(ByteStream stream)
		{
			m_goldCount = stream.ReadInt();
			m_elixirCount = stream.ReadInt();
			m_darkElixirCount = stream.ReadInt();
			m_commonOreCount = stream.ReadInt();
			m_rareOreCount = stream.ReadInt();
			m_epicOreCount = stream.ReadInt();
			m_arrangedWar = stream.ReadInt();

			if (stream.ReadBoolean())
			{
				m_warInstanceId = stream.ReadLong();
			}

			base.Decode(stream);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteInt(m_goldCount);
			encoder.WriteInt(m_elixirCount);
			encoder.WriteInt(m_darkElixirCount);
			encoder.WriteInt(m_commonOreCount);
			encoder.WriteInt(m_rareOreCount);
			encoder.WriteInt(m_epicOreCount);
			encoder.WriteInt(m_arrangedWar);
			encoder.WriteBoolean(m_warInstanceId != null);

			if (m_warInstanceId != null)
			{
				encoder.WriteLong(m_warInstanceId);
			}

			base.Encode(encoder);
		}

		public override int Execute(LogicLevel level)
		{
			LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

			if (playerAvatar != null &&
				playerAvatar.AwardWarLoot(m_goldCount, m_elixirCount, m_darkElixirCount, m_commonOreCount, m_rareOreCount, m_epicOreCount,
										  m_arrangedWar, m_warInstanceId))
			{
				playerAvatar.DeliverWarLoot(level);
				return 0;
			}

			return -1;
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.WAR_LOOT_AWARDED;
		}
	}
}