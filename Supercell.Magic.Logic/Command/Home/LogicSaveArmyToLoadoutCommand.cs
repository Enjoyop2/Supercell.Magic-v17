namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Unit;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>Saves an army that the player put together or got from someone else.</summary>
    public sealed class LogicSaveArmyToLoadoutCommand : LogicCommand
    {
        private string m_name = string.Empty;
        private int m_loadoutIndex;
        private LogicArmyLoadout m_loadout = new LogicArmyLoadout(LogicArmyLoadout.TYPE_SAVED);

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_name = stream.ReadStringReference(64);
            this.m_loadoutIndex = stream.ReadVInt();
            this.m_loadout = new LogicArmyLoadout(LogicArmyLoadout.TYPE_SAVED);
            this.m_loadout.Decode(stream);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteStringReference(this.m_name);
            encoder.WriteVInt(this.m_loadoutIndex);
            this.m_loadout.Encode(encoder);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SAVE_ARMY_TO_LOADOUT;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicSaveArmyToLoadoutCommand::execute (0x1008BE03C)
            if (!level.GetLiveGlobalManager().IsArmyLoadoutsEnabled())
            {
                return -2;
            }

            if (this.m_loadoutIndex < 0)
            {
                return -3;
            }

            if (this.m_loadoutIndex >= LogicLevel.SAVED_ARMY_LOADOUT_COUNT)
            {
                return -4;
            }

            if (this.m_loadout.IsEmpty())
            {
                return -5;
            }

            level.ValidateArmyLoadout(this.m_loadout, -1);
            level.SetSavedArmyLoadout(this.m_loadout, this.m_loadoutIndex);
            return 0;
        }
    }
}
