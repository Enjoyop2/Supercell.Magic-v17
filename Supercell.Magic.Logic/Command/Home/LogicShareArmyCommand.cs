namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Unit;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>The player shares an army as a text that other players can copy.</summary>
    public sealed class LogicShareArmyCommand : LogicCommand
    {
        private LogicArmyLoadout m_loadout;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_loadout = new LogicArmyLoadout(LogicArmyLoadout.TYPE_SAVED);
            this.m_loadout.Decode(stream);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            this.m_loadout.Encode(encoder);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SHARE_ARMY;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicShareArmyCommand::execute (0x100909084)
            if (level.GetGameListener() == null)
            {
                return -1;
            }

            if (this.m_loadout == null)
            {
                return -2;
            }

            if (this.m_loadout.IsEmpty())
            {
                return -3;
            }

            if (ArmyShareUtil.CreateArmyCode(this.m_loadout).Length == 0)
            {
                return -4;
            }

            level.GetGameListener().Slot1552(this.m_loadout);
            return 0;
        }
    }
}
