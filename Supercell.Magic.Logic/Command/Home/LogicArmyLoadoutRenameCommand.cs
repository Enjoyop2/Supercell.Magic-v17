namespace Supercell.Magic.Logic.Command.Home
{
    using System.Linq;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>Gives a saved army a name.</summary>
    public sealed class LogicArmyLoadoutRenameCommand : LogicCommand
    {
        private const int MAX_NAME_LENGTH = 16;

        private string m_name = string.Empty;
        private int m_loadoutIndex;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_name = stream.ReadStringReference(64);
            this.m_loadoutIndex = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteStringReference(this.m_name);
            encoder.WriteVInt(this.m_loadoutIndex);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.ARMY_LOADOUT_RENAME;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicArmyLoadoutRenameCommand::execute (0x100822D9C)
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

            if (this.m_name.Length == 0)
            {
                return -5;
            }

            if (this.m_name.EnumerateRunes().Count() > LogicArmyLoadoutRenameCommand.MAX_NAME_LENGTH)
            {
                return -6;
            }

            level.GetSavedArmyLoadouts()[this.m_loadoutIndex].SetCustomName(this.m_name);
            return 0;
        }
    }
}
