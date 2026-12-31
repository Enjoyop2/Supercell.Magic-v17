namespace Supercell.Magic.Logic.Command.Home
{
    using System.Linq;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicNamePresetCommand : LogicCommand
    {
        private int m_presetId;
        private string m_name = string.Empty;

        public override void Decode(ByteStream stream)
        {
            this.m_presetId = stream.ReadInt();
            this.m_name = stream.ReadStringReference(900000);

            base.Decode(stream);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteInt(this.m_presetId);
            encoder.WriteStringReference(this.m_name);

            base.Encode(encoder);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.NAME_PRESET;
        }

        public override void Destruct()
        {
            base.Destruct();
            this.m_name = null;
        }

        public override int Execute(LogicLevel level)
        {
            if (this.m_presetId < 1)
            {
                return -1;
            }

            if (this.m_presetId > 6)
            {
                return -2;
            }

            if (this.m_name.EnumerateRunes().Count() > 16)
            {
                return -4;
            }

            level.SetArmyPresetName(this.m_presetId, this.m_name);
            return 0;
        }
    }
}