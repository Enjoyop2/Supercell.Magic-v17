using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicNewShopItemsSeenCommand : LogicCommand
	{
		private LogicDataType m_newShopItemsType;
		private int m_newShopItemsIndex;
		private int m_newShopItemsCount;


		public LogicNewShopItemsSeenCommand()
		{
			// LogicNewShopItemsSeenCommand.
		}

		public LogicNewShopItemsSeenCommand(int index, int type, int count)
		{
			m_newShopItemsIndex = index;
			m_newShopItemsType = (LogicDataType)type;
			m_newShopItemsCount = count;
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			m_newShopItemsCount = stream.ReadVInt();
			m_newShopItemsIndex = stream.ReadVInt();
			m_newShopItemsType = (LogicDataType)stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteVInt(m_newShopItemsCount);
			encoder.WriteVInt(m_newShopItemsIndex);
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
				if (m_newShopItemsIndex >= 0 && m_newShopItemsIndex < table.GetItemCount() &&
					level.SetUnlockedShopItemCount((LogicGameObjectData)table.GetItemAt(m_newShopItemsIndex), m_newShopItemsIndex,
												   m_newShopItemsCount, level.GetVillageType()))
				{
					return 0;
				}

				return -2;
			}

			return -1;
		}
	}
}