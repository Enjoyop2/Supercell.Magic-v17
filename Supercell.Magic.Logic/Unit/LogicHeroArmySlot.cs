using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Unit
{
	/// <summary>v17.360.13 LogicHeroArmySlot: a hero with its pet, equipment and mode. The hero may be missing.</summary>
	public class LogicHeroArmySlot : LogicArmySlot
	{
		private const int MAX_ITEMS = 8;

		private LogicPetData m_petData;
		private int m_heroMode;

		private readonly LogicArrayList<LogicData> m_itemDatas = new LogicArrayList<LogicData>();

		public LogicHeroArmySlot()
		{
			// LogicHeroArmySlot.
		}

		public LogicHeroArmySlot(LogicHeroData heroData, LogicPetData petData, LogicArrayList<LogicData> itemDatas, int heroMode)
		{
			if (heroData != null && !TrySetHeroData(heroData, petData, itemDatas, heroMode))
			{
				Debugger.Error("LogicHeroArmySlot::LogicHeroArmySlot: Failed to set data for slot");
			}
		}

		public override int GetSlotType()
		{
			return LogicArmySlotType.HERO;
		}

		public override int GetCount()
		{
			return 1;
		}

		public override bool TrySetCount(int count)
		{
			return false;
		}

		public override bool TrySetCombatItemData(LogicCombatItemData data)
		{
			return false;
		}

		public override LogicArmySlot Clone()
		{
			return new LogicHeroArmySlot(GetHeroData(), m_petData, m_itemDatas, m_heroMode);
		}

		public LogicHeroData GetHeroData()
		{
			return (LogicHeroData)GetCombatItemData();
		}

		public LogicPetData GetPetData()
		{
			return m_petData;
		}

		public LogicArrayList<LogicData> GetItemDatas()
		{
			return m_itemDatas;
		}

		public int GetHeroMode()
		{
			return m_heroMode;
		}

		public bool TrySetHeroData(LogicHeroData heroData, LogicPetData petData, LogicArrayList<LogicData> itemDatas, int heroMode)
		{
			if (heroData == null || !LogicArmySlotType.IsCombatItemAllowed(LogicArmySlotType.HERO, heroData) ||
				!LogicHeroArmySlot.IsPetDataAllowedForHero(petData, heroData) || itemDatas.Size() > heroData.GetItemSlotCount())
			{
				return false;
			}

			for (int i = 0; i < itemDatas.Size(); i++)
			{
				LogicCharacterItemData itemData = (LogicCharacterItemData)itemDatas[i];

				if (itemData != null && (!LogicHeroArmySlot.IsItemDataAllowedForHero(itemData, heroData) || itemDatas.IndexOf(itemData) != i))
				{
					return false;
				}
			}

			if (!LogicHeroArmySlot.IsModeAllowedForHero(heroMode, heroData))
			{
				return false;
			}

			SetCombatItemData(heroData);
			m_petData = petData;
			m_itemDatas.Clear();
			m_itemDatas.AddAll(itemDatas);
			m_heroMode = heroMode;

			return true;
		}

		public bool TrySetPetData(LogicPetData petData)
		{
			if (!LogicHeroArmySlot.IsPetDataAllowedForHero(petData, GetHeroData()))
			{
				return false;
			}

			m_petData = petData;
			return true;
		}

		public bool TrySetItemData(int index, LogicCharacterItemData itemData)
		{
			if (index < 0 || itemData == null || index >= GetHeroData().GetItemSlotCount() ||
				!LogicHeroArmySlot.IsItemDataAllowedForHero(itemData, GetHeroData()))
			{
				return false;
			}

			if (m_itemDatas.IndexOf(itemData) != -1)
			{
				return m_itemDatas[index] == itemData;
			}

			m_itemDatas[index] = itemData;
			return true;
		}

		public bool TrySetHeroMode(int heroMode)
		{
			if (!LogicHeroArmySlot.IsModeAllowedForHero(heroMode, GetHeroData()))
			{
				return false;
			}

			m_heroMode = heroMode;
			return true;
		}

		/// <summary>No pet is fine for any hero.</summary>
		public static bool IsPetDataAllowedForHero(LogicPetData petData, LogicHeroData heroData)
		{
			return heroData != null &&
				   (petData == null || !petData.IsSecondaryTroop() && !petData.IsDeprecated() && !petData.IsEnableByCalendar() &&
					petData.GetVillageType() == heroData.GetVillageType());
		}

		public static bool IsItemDataAllowedForHero(LogicCharacterItemData itemData, LogicHeroData heroData)
		{
			return itemData != null && heroData != null && itemData.IsAllowedForCharacter(heroData);
		}

		public static bool IsModeAllowedForHero(int heroMode, LogicHeroData heroData)
		{
			return heroData != null && (heroMode == 0 || heroMode == 1 && heroData.HasHasAltMode());
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteVInt(m_itemDatas.Size());

			for (int i = 0; i < m_itemDatas.Size(); i++)
			{
				ByteStreamHelper.WriteDataReference(encoder, m_itemDatas[i]);
			}

			encoder.WriteVInt(m_heroMode);
			ByteStreamHelper.WriteDataReference(encoder, m_petData);
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			m_itemDatas.Clear();

			for (int i = 0, size = LogicMath.Min(stream.ReadVInt(), LogicHeroArmySlot.MAX_ITEMS); i < size; i++)
			{
				m_itemDatas.Add(ByteStreamHelper.ReadDataReference(stream, LogicDataType.CHARACTER_ITEM));
			}

			m_heroMode = stream.ReadVInt();
			m_petData = (LogicPetData)ByteStreamHelper.ReadDataReference(stream, LogicDataType.PET);
		}

		public override void Load(LogicJSONObject jsonObject)
		{
			base.Load(jsonObject);

			m_petData = (LogicPetData)LogicJSONHelper.GetDataFromObject(jsonObject, "m_pPetData", LogicDataType.PET, null);
			LogicJSONHelper.CopyDataArray(jsonObject.GetJSONArray("m_itemDatas"), m_itemDatas, LogicDataType.CHARACTER_ITEM);
			m_heroMode = LogicJSONHelper.GetInt(jsonObject, "m_heroMode", 0);
		}

		public override LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = base.Save();

			if (m_petData != null)
			{
				LogicJSONHelper.PutDataToObjectAsInt(jsonObject, "m_pPetData", m_petData);
			}

			if (m_itemDatas.Size() > 0)
			{
				jsonObject.Put("m_itemDatas", LogicJSONHelper.CreateJSONArray(m_itemDatas));
			}

			jsonObject.Put("m_heroMode", new LogicJSONNumber(m_heroMode));
			return jsonObject;
		}
	}
}