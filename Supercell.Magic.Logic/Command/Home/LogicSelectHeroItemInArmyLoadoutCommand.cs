using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Unit;
using Supercell.Magic.Titan.DataStream;

using LogicArmySlotType = Supercell.Magic.Logic.Unit.LogicArmySlotType;

namespace Supercell.Magic.Logic.Command.Home
{
	/// <summary>Changes a piece of equipment of a hero in an army.</summary>
	public sealed class LogicSelectHeroItemInArmyLoadoutCommand : LogicCommand
	{
		private int m_loadoutIndex;
		private LogicCharacterItemData m_itemData;
		private int m_heroSlotIndex;
		private int m_itemSlotIndex;
		private int m_loadoutType;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_loadoutIndex = stream.ReadVInt();
			m_itemData = (LogicCharacterItemData)ByteStreamHelper.ReadDataReference(stream, LogicDataType.CHARACTER_ITEM);
			m_heroSlotIndex = stream.ReadVInt();
			m_itemSlotIndex = stream.ReadVInt();
			m_loadoutType = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteVInt(m_loadoutIndex);
			ByteStreamHelper.WriteDataReference(encoder, m_itemData);
			encoder.WriteVInt(m_heroSlotIndex);
			encoder.WriteVInt(m_itemSlotIndex);
			encoder.WriteVInt(m_loadoutType);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.SELECT_HERO_ITEM_IN_ARMY_LOADOUT;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicSelectHeroItemInArmyLoadoutCommand::execute (0x1008D200C)
			if (!level.GetLiveGlobalManager().IsArmyLoadoutsEnabled())
			{
				return -1;
			}

			if (m_heroSlotIndex < 0)
			{
				return -2;
			}

			LogicArmyLoadout loadout = level.GetArmyLoadout(m_loadoutType, m_loadoutIndex);
			int slotsCount = loadout.GetSlotsCount(LogicArmySlotType.HERO);

			if (m_heroSlotIndex >= slotsCount)
			{
				return -4;
			}

			LogicHeroArmySlot heroSlot = loadout.GetHeroSlotAt(m_heroSlotIndex);
			LogicHeroData heroData = heroSlot.GetHeroData();

			if (heroData == null)
			{
				return -5;
			}

			if (m_itemSlotIndex < 0)
			{
				return -6;
			}

			if (m_itemSlotIndex >= heroData.GetItemSlotCount())
			{
				return -7;
			}

			if (m_itemData == null)
			{
				return -8;
			}

			if (!m_itemData.IsAllowedForCharacter(heroData))
			{
				return -9;
			}

			LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

			if (!playerAvatar.IsCharacterItemUnlocked(m_itemData))
			{
				return -11;
			}

			if (playerAvatar.GetUnitUpgradeLevel(heroData) <
				m_itemData.GetRequiredCharacterLevel(playerAvatar.GetCharacterItemUpgradeLevel(m_itemData)) - 1)
			{
				return -12;
			}

			for (int i = 0; i < slotsCount; i++)
			{
				int itemIndex = loadout.GetHeroSlotAt(i).GetItemDatas().IndexOf(m_itemData);

				if (itemIndex != -1)
				{
					return i == m_heroSlotIndex && itemIndex == m_itemSlotIndex ? 0 : -13;
				}
			}

			heroSlot.TrySetItemData(m_itemSlotIndex, m_itemData);

			if (m_loadoutType == LogicArmyLoadout.TYPE_ACTIVE)
			{
				level.ApplyActiveArmyLoadoutToHeroes(false);
			}

			return 0;
		}
	}
}