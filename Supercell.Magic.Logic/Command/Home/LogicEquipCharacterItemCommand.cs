using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Avatar.Change;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	/// <summary>A hero wears an item in place of the one that is there.</summary>
	public sealed class LogicEquipCharacterItemCommand : LogicCommand
	{
		private int m_slot;
		private LogicCharacterItemData m_itemData;
		private LogicCharacterData m_characterData;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_slot = stream.ReadVInt();
			m_itemData = ByteStreamHelper.ReadDataReference(stream, LogicDataType.CHARACTER_ITEM) as LogicCharacterItemData;
			m_characterData = ByteStreamHelper.ReadDataReference(stream) as LogicCharacterData;
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteVInt(m_slot);
			ByteStreamHelper.WriteDataReference(encoder, m_itemData);
			ByteStreamHelper.WriteDataReference(encoder, m_characterData);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.EQUIP_CHARACTER_ITEM;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicEquipCharacterItemCommand::execute (0x10087926C)
			if (m_characterData == null)
			{
				return -1;
			}

			if (m_itemData == null)
			{
				return -2;
			}

			if (m_slot < 0 || m_slot >= m_characterData.GetItemSlotCount())
			{
				return -3;
			}

			if (!m_itemData.IsAllowedForCharacter(m_characterData))
			{
				return -4;
			}

			LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

			if (playerAvatar == null)
			{
				return -5;
			}

			if (!playerAvatar.IsCharacterItemUnlocked(m_itemData))
			{
				return -6;
			}

			if (m_characterData is LogicHeroData heroData && playerAvatar.GetHeroState(heroData) == 0)
			{
				return -7;
			}

			int requiredLevel = m_itemData.GetRequiredCharacterLevel(playerAvatar.GetCharacterItemUpgradeLevel(m_itemData));

			if (playerAvatar.GetUnitUpgradeLevel(m_characterData) < requiredLevel - 1)
			{
				return -8;
			}

			if (playerAvatar.IsCharacterItemEquipped(m_itemData))
			{
				return -9;
			}

			LogicAvatarChangeListener changeListener = playerAvatar.GetChangeListener();
			LogicCharacterItemData previousItem = playerAvatar.GetEquippedCharacterItemInSlot(m_characterData, m_slot);

			if (previousItem != null)
			{
				playerAvatar.SetCharacterItemEquippedCharacter(previousItem, null);
				playerAvatar.SetCharacterItemEquippedSlot(previousItem, -1);
				changeListener.CommodityCountChanged(2, previousItem, 0);
				changeListener.CommodityCountChanged(3, previousItem, -1);
				changeListener.Slot1168(m_characterData, previousItem, m_slot);
				level.GetGameListener().Slot2120(m_characterData, previousItem, m_slot);
			}

			playerAvatar.SetCharacterItemEquippedCharacter(m_itemData, m_characterData);
			playerAvatar.SetCharacterItemEquippedSlot(m_itemData, m_slot);
			changeListener.CommodityCountChanged(2, m_itemData, m_characterData.GetGlobalID());
			changeListener.CommodityCountChanged(3, m_itemData, m_slot);
			changeListener.Slot1160(m_characterData, m_itemData, m_slot);
			level.GetGameListener().OnCharacterItemEquipped(m_characterData, m_itemData, m_slot);
			return 0;
		}
	}
}