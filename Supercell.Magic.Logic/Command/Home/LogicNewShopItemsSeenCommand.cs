using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicNewShopItemsSeenCommand : LogicCommand
	{
		private LogicDataType m_newShopItemsType;
		private int i_newShopItemsIndex;
		private int i_newShopItemsCount;


		public LogicNewShopItemsSeenCommand()
		{
			// LogicNewShopItemsSeenCommand.
		}

		public LogicNewShopItemsSeenCommand(int index, int type, int count)
		{
			i_newShopItemsIndex = index;
			m_newShopItemsType = (LogicDataType)type;
			i_newShopItemsCount = count;
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			i_newShopItemsCount = stream.ReadVInt();
			i_newShopItemsIndex = stream.ReadVInt();
			m_newShopItemsType = (LogicDataType)stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteVInt(i_newShopItemsCount);
			encoder.WriteVInt(i_newShopItemsIndex);
			encoder.WriteVInt((int)m_newShopItemsType);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.NEW_SHOP_ITEMS_SEEN;
		}

		public override void Destruct()
		{
			base.Destruct();
		}

		public override int Execute(LogicLevel level)
		{
			if (m_newShopItemsType == LogicDataType.BUILDING ||
				m_newShopItemsType == LogicDataType.TRAP ||
				m_newShopItemsType == LogicDataType.DECO)
			{
				LogicDataTable table = LogicDataTables.GetTable(m_newShopItemsType);

				// Not in Game.i64: the client reads past the table, the server refuses the index.
				if (i_newShopItemsIndex >= 0 && i_newShopItemsIndex < table.GetItemCount() &&
					level.SetUnlockedShopItemCount((LogicGameObjectData)table.GetItemAt(i_newShopItemsIndex), i_newShopItemsIndex,
												   i_newShopItemsCount, level.GetVillageType()))
				{
					return 0;
				}

				return -2;
			}

			return -1;
		}
	}
}