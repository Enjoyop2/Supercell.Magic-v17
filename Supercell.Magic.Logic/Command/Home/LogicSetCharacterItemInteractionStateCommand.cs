using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	/// <summary>The player has seen an item (1) or used it (2).</summary>
	public sealed class LogicSetCharacterItemInteractionStateCommand : LogicCommand
	{
		private int i_state;
		private LogicCharacterItemData m_itemData;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			i_state = stream.ReadVInt();
			m_itemData = ByteStreamHelper.ReadDataReference(stream, LogicDataType.CHARACTER_ITEM) as LogicCharacterItemData;
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteVInt(i_state);
			ByteStreamHelper.WriteDataReference(encoder, m_itemData);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.SET_CHARACTER_ITEM_INTERACTION_STATE;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicSetCharacterItemInteractionStateCommand::execute (0x1008E8300)
			if (m_itemData == null)
			{
				return -1;
			}

			if (i_state < 0 || i_state > 2)
			{
				return -2;
			}

			LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

			if (playerAvatar == null)
			{
				return -3;
			}

			int previousState = playerAvatar.GetCharacterItemInteractionState(m_itemData);

			if (previousState == i_state)
			{
				return -4;
			}

			playerAvatar.SetCharacterItemInteractionState(m_itemData, i_state);
			playerAvatar.GetChangeListener().CommodityCountChanged(4, m_itemData, i_state);

			if (previousState == 0)
			{
				playerAvatar.GetChangeListener().Slot1184(m_itemData);
				level.GetGameListener().Slot2136(m_itemData);
			}

			if (i_state == 2)
			{
				playerAvatar.GetChangeListener().Slot1192(m_itemData);
				level.GetGameListener().OnCharacterItemInteracted(m_itemData);
			}

			return 0;
		}
	}
}