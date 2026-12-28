namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.CSV;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicDeployStepData : LogicData
    {
        private int m_radius;
        private bool m_waitUntilDestroyed;
        private int m_duration;
        private bool m_forceLocation;
        private bool m_showObject;
        private bool m_useAbility;
        private bool m_waitForMoveCommand;
        private bool m_forceType;
        private string m_value136 = string.Empty;
        private LogicData m_deployType;
        private int m_slowdownPercentage;
        private bool m_forceExactLocation;
        private int m_objectGID;
        private bool m_pauseGame;
        private readonly LogicArrayList<int> m_posX = new();
        private readonly LogicArrayList<int> m_posY = new();
        private readonly LogicArrayList<int> m_deployCount = new();

        public LogicDeployStepData() : this(null, null)
        {
        }

        public LogicDeployStepData(CSVRow row, LogicDataTable table) : base(row, table)
        {
        }

        public override void CreateReferences()
        {
            base.CreateReferences();
            // The campaign parser copies the row TID to offset 136 before releasing the CSV (0x1009E11B0).
            this.m_value136 = this.GetTID();
            for (int i = 0; i < this.GetArraySize("DeployCount"); i++)
            {
                this.m_posX.Add(this.GetIntegerValue("PosX", i));
                this.m_posY.Add(this.GetIntegerValue("PosY", i));
                this.m_deployCount.Add(this.GetIntegerValue("DeployCount", i));
            }

            this.m_radius = (this.GetIntegerValue("Radius", 0) << 9) / 100;
            string name = this.GetValue("DeployType", 0);
            if (!string.IsNullOrEmpty(name))
            {
                bool capital = this.GetBooleanValue("IsCapital", 0);
                this.m_deployType = LogicDataTables.GetTable(capital ? LogicDataType.CAPITAL_CHARACTER : LogicDataType.CHARACTER).GetDataByName(name, null) ??
                                    LogicDataTables.GetTable(capital ? LogicDataType.CAPITAL_SPELL : LogicDataType.SPELL).GetDataByName(name, null) ??
                                    (capital ? null : LogicDataTables.GetHeroByName(name, null));
            }

            int slowdown = this.GetIntegerValue("SlowdownPercentage", 0);
            this.m_slowdownPercentage = slowdown == 0 ? 100 : LogicMath.Clamp(slowdown, 10, 100);
            this.m_duration = this.GetIntegerValue("Duration", 0);
            this.m_objectGID = this.GetIntegerValue("ObjectGID", 0);
            this.m_waitUntilDestroyed = this.GetBooleanValue("WaitUntilDestroyed", 0);
            this.m_forceLocation = this.GetBooleanValue("ForceLocation", 0);
            this.m_showObject = this.GetBooleanValue("ShowObject", 0);
            this.m_useAbility = this.GetBooleanValue("UseAbility", 0);
            this.m_waitForMoveCommand = this.GetBooleanValue("WaitForMoveCommand", 0);
            this.m_forceType = this.GetBooleanValue("ForceType", 0);
            this.m_forceExactLocation = this.GetBooleanValue("ForceExactLocation", 0);
            this.m_pauseGame = this.GetBooleanValue("PauseGame", 0);
            this.m_forceLocation |= this.m_forceExactLocation;
        }

        // LogicDeployStepData::createReferences2 (0x100A27EF4).
        public override void CreateReferences2()
        {
            if (!this.m_useAbility || this.m_deployType is not LogicCombatItemData item)
                return;

            int type = item.GetCombatItemType();
            this.m_useAbility = type == LogicCombatItemData.COMBAT_ITEM_TYPE_HERO ||
                                type == LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE && ((LogicCharacterData) item).HasSpecialAbilities(0);
        }

        // LogicDeployStepData::clone (0x100A28A2C) copies the wire fields without the source CSV.
        public LogicDeployStepData Clone()
        {
            var copy = new LogicDeployStepData
            {
                m_radius = this.m_radius,
                m_waitUntilDestroyed = this.m_waitUntilDestroyed,
                m_duration = this.m_duration,
                m_forceLocation = this.m_forceLocation,
                m_showObject = this.m_showObject,
                m_useAbility = this.m_useAbility,
                m_waitForMoveCommand = this.m_waitForMoveCommand,
                m_forceType = this.m_forceType,
                m_value136 = this.m_value136,
                m_deployType = this.m_deployType,
                m_slowdownPercentage = this.m_slowdownPercentage,
                m_forceExactLocation = this.m_forceExactLocation,
                m_objectGID = this.m_objectGID,
                m_pauseGame = this.m_pauseGame
            };
            copy.m_posX.AddAll(this.m_posX);
            copy.m_posY.AddAll(this.m_posY);
            copy.m_deployCount.AddAll(this.m_deployCount);
            return copy;
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteVInt(this.m_radius);
            encoder.WriteBoolean(this.m_waitUntilDestroyed);
            encoder.WriteVInt(this.m_duration);
            encoder.WriteBoolean(this.m_forceLocation);
            encoder.WriteBoolean(this.m_showObject);
            encoder.WriteBoolean(this.m_useAbility);
            encoder.WriteBoolean(this.m_waitForMoveCommand);
            encoder.WriteBoolean(this.m_forceType);
            encoder.WriteString(this.m_value136);
            ByteStreamHelper.WriteDataReference(encoder, this.m_deployType);
            encoder.WriteVInt(this.m_slowdownPercentage);
            encoder.WriteBoolean(this.m_forceExactLocation);
            encoder.WriteVInt(this.m_objectGID);
            encoder.WriteBoolean(this.m_pauseGame);
            ByteStreamHelper.WriteIntArrayList(encoder, this.m_posX);
            ByteStreamHelper.WriteIntArrayList(encoder, this.m_posY);
            ByteStreamHelper.WriteIntArrayList(encoder, this.m_deployCount);
        }

        public void Decode(ByteStream stream)
        {
            this.m_radius = stream.ReadVInt();
            this.m_waitUntilDestroyed = stream.ReadBoolean();
            this.m_duration = stream.ReadVInt();
            this.m_forceLocation = stream.ReadBoolean();
            this.m_showObject = stream.ReadBoolean();
            this.m_useAbility = stream.ReadBoolean();
            this.m_waitForMoveCommand = stream.ReadBoolean();
            this.m_forceType = stream.ReadBoolean();
            this.m_value136 = stream.ReadString(32);
            this.m_deployType = ByteStreamHelper.ReadDataReference(stream);
            this.m_slowdownPercentage = stream.ReadVInt();
            this.m_forceExactLocation = stream.ReadBoolean();
            this.m_objectGID = stream.ReadVInt();
            this.m_pauseGame = stream.ReadBoolean();
            ByteStreamHelper.ReadIntArrayList(stream, this.m_posX);
            ByteStreamHelper.ReadIntArrayList(stream, this.m_posY);
            ByteStreamHelper.ReadIntArrayList(stream, this.m_deployCount);
        }
    }
}
