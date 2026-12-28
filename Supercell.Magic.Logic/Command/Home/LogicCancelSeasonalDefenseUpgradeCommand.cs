namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>Stops the upgrade of a module and gives a part of its price back.</summary>
    public sealed class LogicCancelSeasonalDefenseUpgradeCommand : LogicCommand
    {
        private LogicSeasonalDefenseModuleData m_moduleData;

        public override void Decode(ByteStream stream)
        {
            // v17.360.13 LogicCancelSeasonalDefenseUpgradeCommand::decode (0x10084078C)
            base.Decode(stream);
            this.m_moduleData = (LogicSeasonalDefenseModuleData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.SEASONAL_DEFENSE_MODULE);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            ByteStreamHelper.WriteDataReference(encoder, this.m_moduleData);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.CANCEL_SEASONAL_DEFENSE_UPGRADE;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicCancelSeasonalDefenseUpgradeCommand::execute (0x1008406A4)
            LogicSeasonalDefenseComponent seasonalDefenseComponent = level.GetGameObjectManager().GetSeasonalDefenseBuilding()?.GetSeasonalDefenseComponent();

            if (seasonalDefenseComponent == null)
            {
                return -1;
            }

            if (!seasonalDefenseComponent.IsModuleUpgrading(this.m_moduleData))
            {
                return -3;
            }

            seasonalDefenseComponent.CancelUpgrading(this.m_moduleData, LogicDataTables.GetGlobals().GetBuildCancelMultiplier());
            return 0;
        }
    }
}
