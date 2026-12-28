namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    /// <summary>Changes the troops that the player asks the clan for.</summary>
    public sealed class LogicUpdateReinforcementUnitsCommand : LogicCommand
    {
        private const int MAX_UNITS = 128;

        private readonly LogicArrayList<LogicDataSlot> m_units = new LogicArrayList<LogicDataSlot>();

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            for (int i = 0, size = LogicMath.Min(stream.ReadVInt(), LogicUpdateReinforcementUnitsCommand.MAX_UNITS); i < size; i++)
            {
                if (stream.ReadBoolean())
                {
                    LogicDataSlot slot = new LogicDataSlot(null, 0);
                    slot.Decode(stream);

                    // Not in Game.i64: the home could not be saved with anything but units.
                    if (slot.GetData() is LogicCombatItemData)
                    {
                        this.m_units.Add(slot);
                    }
                }
            }
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteVInt(this.m_units.Size());

            for (int i = 0; i < this.m_units.Size(); i++)
            {
                encoder.WriteBoolean(true);
                this.m_units[i].Encode(encoder);
            }
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.UPDATE_REINFORCEMENT_UNITS;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicUpdateReinforcementUnitsCommand::execute (0x10094D7FC)
            if (!LogicDataTables.GetGlobals().EnableRequiredTroopRequest() && this.m_units.Size() > 0)
            {
                return -2;
            }

            if (level.GetGameObjectManagerAt(0).GetAllianceCastle() == null)
            {
                return -1;
            }

            LogicArrayList<LogicDataSlot> units = new LogicArrayList<LogicDataSlot>();

            if (this.m_units.Size() > 0)
            {
                LogicArrayList<LogicUnitSlot> allianceUnits = level.GetHomeOwnerAvatar().GetAllianceUnits();

                LogicDataSlot.CopyArray(this.m_units, units);

                for (int i = 0; i < allianceUnits.Size(); i++)
                {
                    if (allianceUnits[i].GetCount() > 0)
                    {
                        LogicDataSlot.AddCount(units, allianceUnits[i].GetData(), allianceUnits[i].GetCount());
                    }
                }
            }

            level.SetRequiredReinforcements(units);
            return 0;
        }
    }
}
