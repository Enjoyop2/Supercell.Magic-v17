namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Unit;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    /// <summary>Puts the saved armies into another order.</summary>
    public sealed class LogicReorderPresetLoadoutCommand : LogicCommand
    {
        private const int MAX_ITEMS = 16;

        private LogicArrayList<int> m_order;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            if (stream.ReadBoolean())
            {
                this.m_order = new LogicArrayList<int>();

                for (int i = 0, size = LogicMath.Min(stream.ReadVInt(), LogicReorderPresetLoadoutCommand.MAX_ITEMS); i < size; i++)
                {
                    this.m_order.Add(stream.ReadVInt());
                }
            }
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteBoolean(this.m_order != null);

            if (this.m_order != null)
            {
                encoder.WriteVInt(this.m_order.Size());

                for (int i = 0; i < this.m_order.Size(); i++)
                {
                    encoder.WriteVInt(this.m_order[i]);
                }
            }
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.REORDER_PRESET_LOADOUT;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicReorderPresetLoadoutCommand::execute (0x1008B3C44)
            if (this.m_order == null || this.m_order.Size() != LogicLevel.SAVED_ARMY_LOADOUT_COUNT)
            {
                return -1;
            }

            LogicArrayList<LogicArmyLoadout> loadouts = new LogicArrayList<LogicArmyLoadout>();
            bool duplicate = false;

            for (int i = 0; i < this.m_order.Size(); i++)
            {
                if (this.m_order[i] < 0 || this.m_order[i] >= LogicLevel.SAVED_ARMY_LOADOUT_COUNT)
                {
                    return -2;
                }

                duplicate |= this.m_order.IndexOf(this.m_order[i]) != i;
                loadouts.Add(level.GetSavedArmyLoadouts()[this.m_order[i]]);
            }

            if (duplicate)
            {
                return -3;
            }

            for (int i = 0; i < loadouts.Size(); i++)
            {
                level.ValidateArmyLoadout(loadouts[i], -1);
                level.SetSavedArmyLoadout(loadouts[i], i);
            }

            return 0;
        }
    }
}
