namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicInteractWithSceneryEventCommand : LogicCommand
    {
        private int m_locationId = -1;
        private int m_sceneryId = -1;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_locationId = stream.ReadVInt();
            this.m_sceneryId = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_locationId);
            encoder.WriteVInt(this.m_sceneryId);
        }

        public override int Execute(LogicLevel level)
        {
            LogicData data = LogicDataTables.GetDataById(this.m_sceneryId);
            if (data == null)
                return -11;
            if (data is not LogicVillageBackgroundData scenery || !level.HasVillageBackground(scenery, false))
                return -3;
            if (scenery.IsEnableByCalendar() && level?.HasSceneryEvent(scenery) != true)
                return -12;
            var entry = level?.GetSceneryEvent(scenery, this.m_locationId);
            if (entry == null)
                return scenery.IsEnableByCalendar() ? -13 : -19;
            if (!entry.HasItem(this.m_locationId))
                return -14;
            if (!entry.IsActive())
                return -16;
            if (entry.IsInteractionRecorded())
                level.InteractWithSceneryEvent(this.m_locationId);
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.INTERACT_WITH_SCENERY_EVENT;
        }
    }
}
