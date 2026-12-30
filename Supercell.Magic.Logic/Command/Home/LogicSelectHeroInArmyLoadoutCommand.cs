using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Unit;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Util;

using LogicArmySlotType = Supercell.Magic.Logic.Unit.LogicArmySlotType;

namespace Supercell.Magic.Logic.Command.Home
{
	/// <summary>Puts a hero into a place of an army.</summary>
	public sealed class LogicSelectHeroInArmyLoadoutCommand : LogicCommand
	{
		private int m_loadoutIndex;
		private LogicHeroData m_heroData;
		private int m_heroSlotIndex;
		private int m_loadoutType;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_loadoutIndex = stream.ReadVInt();
			m_heroData = (LogicHeroData)ByteStreamHelper.ReadDataReference(stream, LogicDataType.HERO);
			m_heroSlotIndex = stream.ReadVInt();
			m_loadoutType = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteVInt(m_loadoutIndex);
			ByteStreamHelper.WriteDataReference(encoder, m_heroData);
			encoder.WriteVInt(m_heroSlotIndex);
			encoder.WriteVInt(m_loadoutType);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.SELECT_HERO_IN_ARMY_LOADOUT;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicSelectHeroInArmyLoadoutCommand::execute (0x1008D0DE4)
			if (!level.GetLiveGlobalManager().IsArmyLoadoutsEnabled())
			{
				return -1;
			}

			if (m_heroSlotIndex < 0)
			{
				return -3;
			}

			LogicBuilding heroTavern = level.GetGameObjectManager().GetHeroTavern();

			if (heroTavern == null)
			{
				return -4;
			}

			if (m_heroSlotIndex >= heroTavern.GetHeroTavernComponent().GetNumHeroSlots())
			{
				return -5;
			}

			if (m_heroData == null)
			{
				return -6;
			}

			if (m_heroData.GetVillageType() != 0)
			{
				return -7;
			}

			LogicAvatar homeOwnerAvatar = level.GetHomeOwnerAvatar();

			if (homeOwnerAvatar.GetHeroState(m_heroData) == 0)
			{
				return -9;
			}

			LogicArmyLoadout loadout = level.GetArmyLoadout(m_loadoutType, m_loadoutIndex);
			int currentIndex = loadout.GetItemIndex(LogicArmySlotType.HERO, m_heroData);

			if (currentIndex == m_heroSlotIndex)
			{
				return 0;
			}

			loadout.TryInsertEmptyHeroSlots(m_heroSlotIndex);

			if (currentIndex != -1)
			{
				loadout.SwapSlots(LogicArmySlotType.HERO, currentIndex, m_heroSlotIndex);
			}
			else
			{
				LogicArrayList<LogicData> items = new LogicArrayList<LogicData>();
				LogicPetData pet = homeOwnerAvatar.GetPet(m_heroData, true);

				homeOwnerAvatar.AddEquippedCharacterItems(m_heroData, items);

				// Another hero of the army can have the pet already.
				for (int i = 0; i < loadout.GetSlotsCount(LogicArmySlotType.HERO); i++)
				{
					if (i != m_heroSlotIndex && loadout.GetHeroSlotAt(i).GetPetData() == pet)
					{
						pet = null;
					}
				}

				if (!loadout.GetHeroSlotAt(m_heroSlotIndex).TrySetHeroData(m_heroData, pet, items, homeOwnerAvatar.GetHeroMode(m_heroData)))
				{
					return -10;
				}
			}

			if (m_loadoutType == LogicArmyLoadout.TYPE_ACTIVE)
			{
				level.ApplyActiveArmyLoadoutToHeroes(false);
			}

			return 0;
		}
	}
}