namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicSetAccountFlagToLevelCommand : LogicCommand
    {
        private int m_flag;
        private bool m_value;

        public override void Decode(ByteStream stream)
        {
            this.m_flag = stream.ReadInt();
            this.m_value = stream.ReadBoolean();

            base.Decode(stream);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteInt(this.m_flag);
            encoder.WriteBoolean(this.m_value);

            base.Encode(encoder);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SET_ACCOUNT_FLAG_TO_LEVEL;
        }

        public override void Destruct()
        {
            base.Destruct();
        }

        public override int Execute(LogicLevel level)
        {
            switch (this.m_flag)
            {
                case 0:
                    level.SetHelpOpened(this.m_value);
                    break;
                case 1:
                    level.SetEditModeShown();
                    break;
                case 2:
                    level.SetValue921(this.m_value);
                    break;
                case 3:
                    level.SetValue922(this.m_value);
                    break;
                default:
                    return -1;
            }

            return 0;
        }
    }
}