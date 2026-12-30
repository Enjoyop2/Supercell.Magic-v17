using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public class LogicSetLeagueMedalShopItemSeenCommand : LogicCommand
	{
		private LogicData m_data;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			m_data = ByteStreamHelper.ReadDataReference(stream);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			ByteStreamHelper.WriteDataReference(encoder, m_data);
		}

		public override int Execute(LogicLevel level)
		{
			if (m_data == null)
			{
				return -1;
			}

			level.GetLastSeenManager().SetLeagueMedalShopItemSeen(m_data, true);
			return 0;
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.SET_LEAGUE_MEDAL_SHOP_ITEM_SEEN;
		}
	}
}