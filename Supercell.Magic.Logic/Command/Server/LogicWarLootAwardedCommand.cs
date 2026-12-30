using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Command.Server
{
	public class LogicWarLootAwardedCommand : LogicServerCommand
	{
		private LogicLong m_warInstanceId;

		private int i_goldCount;
		private int i_elixirCount;
		private int i_darkElixirCount;
		private int i_commonOreCount;
		private int i_rareOreCount;
		private int i_epicOreCount;
		private int i_arrangedWar;

		public void SetWarInstanceId(LogicLong value) => m_warInstanceId = value;

		public void SetGoldCount(int value) => i_goldCount = value;

		public void SetElixirCount(int value) => i_elixirCount = value;

		public void SetDarkElixirCount(int value) => i_darkElixirCount = value;

		public void SetCommonOreCount(int value) => i_commonOreCount = value;

		public void SetRareOreCount(int value) => i_rareOreCount = value;

		public void SetEpicOreCount(int value) => i_epicOreCount = value;

		public void SetArrangedWar(int value) => i_arrangedWar = value;

		public override void Decode(ByteStream stream)
		{
			i_goldCount = stream.ReadInt();
			i_elixirCount = stream.ReadInt();
			i_darkElixirCount = stream.ReadInt();
			i_commonOreCount = stream.ReadInt();
			i_rareOreCount = stream.ReadInt();
			i_epicOreCount = stream.ReadInt();
			i_arrangedWar = stream.ReadInt();

			if (stream.ReadBoolean())
			{
				m_warInstanceId = stream.ReadLong();
			}

			base.Decode(stream);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteInt(i_goldCount);
			encoder.WriteInt(i_elixirCount);
			encoder.WriteInt(i_darkElixirCount);
			encoder.WriteInt(i_commonOreCount);
			encoder.WriteInt(i_rareOreCount);
			encoder.WriteInt(i_epicOreCount);
			encoder.WriteInt(i_arrangedWar);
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
				playerAvatar.AwardWarLoot(i_goldCount, i_elixirCount, i_darkElixirCount, i_commonOreCount, i_rareOreCount, i_epicOreCount,
										  i_arrangedWar, m_warInstanceId))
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