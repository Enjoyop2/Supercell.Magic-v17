namespace Supercell.Magic.Logic.Unit
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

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
            if (heroData != null && !this.TrySetHeroData(heroData, petData, itemDatas, heroMode))
            {
                Debugger.Error("LogicHeroArmySlot::LogicHeroArmySlot: Failed to set data for slot");
            }
        }

        public static LogicHeroArmySlot CreateFromAvatar(LogicAvatar avatar, LogicHeroData heroData)
        {
            LogicArrayList<LogicData> itemDatas = new LogicArrayList<LogicData>();

            for (int i = 0; i < heroData.GetItemSlotCount(); i++)
            {
                LogicCharacterItemData itemData = avatar.GetEquippedCharacterItemInSlot(heroData, i);

                if (itemData != null)
                {
                    itemDatas.Add(i, itemData);
                }
            }

            LogicPetData petData = avatar.GetPet(heroData, false);

            return new LogicHeroArmySlot(heroData, LogicHeroArmySlot.IsPetDataAllowedForHero(petData, heroData) ? petData : null, itemDatas, avatar.GetHeroMode(heroData));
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
            return new LogicHeroArmySlot(this.GetHeroData(), this.m_petData, this.m_itemDatas, this.m_heroMode);
        }

        public LogicHeroData GetHeroData()
        {
            return (LogicHeroData) this.GetCombatItemData();
        }

        public LogicPetData GetPetData()
        {
            return this.m_petData;
        }

        public LogicArrayList<LogicData> GetItemDatas()
        {
            return this.m_itemDatas;
        }

        public int GetHeroMode()
        {
            return this.m_heroMode;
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
                LogicCharacterItemData itemData = (LogicCharacterItemData) itemDatas[i];

                if (itemData != null && (!LogicHeroArmySlot.IsItemDataAllowedForHero(itemData, heroData) || itemDatas.IndexOf(itemData) != i))
                {
                    return false;
                }
            }

            if (!LogicHeroArmySlot.IsModeAllowedForHero(heroMode, heroData))
            {
                return false;
            }

            this.SetCombatItemData(heroData);
            this.m_petData = petData;
            this.m_itemDatas.Clear();
            this.m_itemDatas.AddAll(itemDatas);
            this.m_heroMode = heroMode;

            return true;
        }

        public bool TrySetPetData(LogicPetData petData)
        {
            if (!LogicHeroArmySlot.IsPetDataAllowedForHero(petData, this.GetHeroData()))
            {
                return false;
            }

            this.m_petData = petData;
            return true;
        }

        public bool TrySetItemData(int index, LogicCharacterItemData itemData)
        {
            if (index < 0 || itemData == null || index >= this.GetHeroData().GetItemSlotCount() ||
                !LogicHeroArmySlot.IsItemDataAllowedForHero(itemData, this.GetHeroData()))
            {
                return false;
            }

            if (this.m_itemDatas.IndexOf(itemData) != -1)
            {
                return this.m_itemDatas[index] == itemData;
            }

            this.m_itemDatas[index] = itemData;
            return true;
        }

        public bool TrySetHeroMode(int heroMode)
        {
            if (!LogicHeroArmySlot.IsModeAllowedForHero(heroMode, this.GetHeroData()))
            {
                return false;
            }

            this.m_heroMode = heroMode;
            return true;
        }

        public static bool IsPetDataAllowedForHero(LogicPetData petData, LogicHeroData heroData)
        {
            return heroData != null &&
                   (petData == null || !petData.IsSecondaryTroop() && !petData.IsDeprecated() && !petData.IsEnableByCalendar() &&
                    petData.GetVillageType() == heroData.GetVillageType());
        }

        public static bool IsItemDataAllowedForHero(LogicCharacterItemData itemData, LogicHeroData heroData)
        {
            return itemData != null && heroData != null && itemData.IsAllowedForCharacter(heroData) && !itemData.IsDeprecated();
        }

        public static bool IsModeAllowedForHero(int heroMode, LogicHeroData heroData)
        {
            return heroData != null && (heroMode == 0 || heroMode == 1 && heroData.HasHasAltMode());
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_heroMode);
            ByteStreamHelper.WriteDataReference(encoder, this.m_petData);
            encoder.WriteVInt(this.m_itemDatas.Size());

            for (int i = 0; i < this.m_itemDatas.Size(); i++)
            {
                ByteStreamHelper.WriteDataReference(encoder, this.m_itemDatas[i]);
            }
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_heroMode = stream.ReadVInt();
            this.m_petData = (LogicPetData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.PET);
            this.m_itemDatas.Clear();

            for (int i = 0, size = LogicMath.Min(stream.ReadVInt(), LogicHeroArmySlot.MAX_ITEMS); i < size; i++)
            {
                this.m_itemDatas.Add(ByteStreamHelper.ReadDataReference(stream, LogicDataType.CHARACTER_ITEM));
            }
        }

        public override void Load(LogicJSONObject jsonObject)
        {
            base.Load(jsonObject);

            this.m_petData = (LogicPetData) LogicJSONHelper.GetDataFromObject(jsonObject, "m_pPetData", LogicDataType.PET, null);
            LogicJSONHelper.CopyDataArray(jsonObject.GetJSONArray("m_itemDatas"), this.m_itemDatas, LogicDataType.CHARACTER_ITEM);
            this.m_heroMode = LogicJSONHelper.GetInt(jsonObject, "m_heroMode", 0);
        }

        public override LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = base.Save();

            if (this.m_petData != null)
            {
                LogicJSONHelper.PutDataToObjectAsInt(jsonObject, "m_pPetData", this.m_petData);
            }

            if (this.m_itemDatas.Size() > 0)
            {
                jsonObject.Put("m_itemDatas", LogicJSONHelper.CreateJSONArray(this.m_itemDatas));
            }

            jsonObject.Put("m_heroMode", new LogicJSONNumber(this.m_heroMode));
            return jsonObject;
        }
    }
}
