namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>The player looks for a place for a building.</summary>
    public sealed class LogicStartPlacingBuildingCommand : LogicCommand
    {
        private LogicBuildingData m_buildingData;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_buildingData = ByteStreamHelper.ReadDataReference(stream, LogicDataType.BUILDING) as LogicBuildingData;
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            ByteStreamHelper.WriteDataReference(encoder, this.m_buildingData);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.START_PLACING_BUILDING;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicStartPlacingBuildingCommand::execute (0x1009229EC)
            level.GetMissionManager().OnBuildingPlacementStarted(this.m_buildingData);
            return 0;
        }
    }
}
