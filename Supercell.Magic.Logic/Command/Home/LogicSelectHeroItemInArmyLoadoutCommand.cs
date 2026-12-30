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
		private int i_loadoutIndex;
		private LogicCharacterItemData m_itemData;
		private int i_heroSlotIndex;
		private int i_itemSlotIndex;
		private int i_loadoutType;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			i_loadoutIndex = stream.ReadVInt();
			m_itemData = (LogicCharacterItemData)ByteStreamHelper.ReadDataReference(stream, LogicDataType.CHARACTER_ITEM);
			i_heroSlotIndex = stream.ReadVInt();
			i_itemSlotIndex = stream.ReadVInt();
			i_loadoutType = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteVInt(i_loadoutIndex);
			ByteStreamHelper.WriteDataReference(encoder, m_itemData);
			encoder.WriteVInt(i_heroSlotIndex);
			encoder.WriteVInt(i_itemSlotIndex);
			encoder.WriteVInt(i_loadoutType);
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

			if (i_heroSlotIndex < 0)
			{
				return -2;
			}

			LogicArmyLoadout loadout = level.GetArmyLoadout(i_loadoutType, i_loadoutIndex);
			int slotsCount = loadout.GetSlotsCount(LogicArmySlotType.HERO);

			if (i_heroSlotIndex >= slotsCount)
			{
				return -4;
			}

			LogicHeroArmySlot heroSlot = loadout.GetHeroSlotAt(i_heroSlotIndex);
			LogicHeroData heroData = heroSlot.GetHeroData();

			if (heroData == null)
			{
				return -5;
			}

			if (i_itemSlotIndex < 0)
			{
				return -6;
			}

			if (i_itemSlotIndex >= heroData.GetItemSlotCount())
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
					return i == i_heroSlotIndex && itemIndex == i_itemSlotIndex ? 0 : -13;
				}
			}

			heroSlot.TrySetItemData(i_itemSlotIndex, m_itemData);

			if (i_loadoutType == LogicArmyLoadout.TYPE_ACTIVE)
			{
				level.ApplyActiveArmyLoadoutToHeroes(false);
			}

			return 0;
		}
	}
}