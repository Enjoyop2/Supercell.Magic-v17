namespace Supercell.Magic.Logic.Command.Battle
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;

    public sealed class LogicBuilderBaseChangeUnitCommand : LogicCommand
    {
        private LogicData m_slotData;
        private LogicCharacterData m_unitData;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_unitData = (LogicCharacterData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.CHARACTER);
            this.m_slotData = ByteStreamHelper.ReadDataReference(stream, LogicDataType.BB_UNIT_SLOT);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            ByteStreamHelper.WriteDataReference(encoder, this.m_unitData);
            ByteStreamHelper.WriteDataReference(encoder, this.m_slotData);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.BUILDER_BASE_CHANGE_UNIT;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_slotData = null;
            this.m_unitData = null;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicBuilderBaseChangeUnitCommand::execute (0x100829EA8)
            if (level.GetVillageType() != 1)
            {
                return -1;
            }

            // The army of a Builder Base challenge is fixed.
            if (level.GetMatchType() == 9)
            {
                return -2;
            }

            if (this.m_slotData == null || this.m_slotData.GetBooleanValue("Hero", 0))
            {
                return -3;
            }

            if (this.m_unitData == null)
            {
                return -4;
            }

            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();
            LogicBuilderBaseUnitSlot slot = playerAvatar.GetBuilderBaseUnitSlot(this.m_slotData);

            if (slot == null)
            {
                return -5;
            }

            if (slot.Stage > level.GetStage())
            {
                return -6;
            }

            if (slot.UnitCount != slot.TotalUnitCount)
            {
                return -7;
            }

            if (!level.GetCalendar().IsProductionEnabled(this.m_unitData))
            {
                return -8;
            }

            if (level.GetState() != 5 && !this.m_unitData.IsUnlockedForProductionHouseLevel(playerAvatar.GetVillage2BarrackLevel(), level))
            {
                return -9;
            }

            if (slot.Unit == this.m_unitData)
            {
                return -10;
            }

            if (!level.GetGameMode().IsInAttackPreparationMode())
            {
                return -11;
            }

            LogicData previousUnit = slot.Unit;
            slot.Unit = this.m_unitData;
            slot.UnitCount = this.m_unitData.GetUnitsInCamp(playerAvatar.GetUnitUpgradeLevelWithBooster(this.m_unitData));
            slot.TotalUnitCount = slot.UnitCount;

            playerAvatar.SetCommodityCount(12, this.m_slotData, this.m_unitData.GetGlobalID());
            playerAvatar.GetChangeListener().CommodityCountChanged(12, this.m_slotData, this.m_unitData.GetGlobalID());
            level.GetGameListener().BuilderBaseUnitsChanged(slot, previousUnit);

            return 0;
        }

        public override void LoadFromJSON(LogicJSONObject jsonRoot)
        {
            LogicJSONObject baseObject = jsonRoot.GetJSONObject("base");

            if (baseObject == null)
            {
                Debugger.Error("Replay LogicChangeUnitVillage2Command load failed! Base missing!");
            }

            base.LoadFromJSON(baseObject);

            this.m_slotData = LogicJSONHelper.GetDataFromObject(jsonRoot, "s", LogicDataType.BB_UNIT_SLOT, null);
            this.m_unitData = (LogicCharacterData) LogicJSONHelper.GetDataFromObject(jsonRoot, "u", LogicDataType.CHARACTER, null);
        }

        public override LogicJSONObject GetJSONForReplay()
        {
            LogicJSONObject jsonObject = new LogicJSONObject();

            LogicJSONHelper.PutDataToObjectAsInt(jsonObject, "s", this.m_slotData);
            LogicJSONHelper.PutDataToObjectAsInt(jsonObject, "u", this.m_unitData);
            jsonObject.Put("base", base.GetJSONForReplay());

            return jsonObject;
        }
    }
}
