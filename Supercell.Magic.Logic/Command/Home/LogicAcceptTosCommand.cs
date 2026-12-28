namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>The player accepts a version of the terms of service.</summary>
    public sealed class LogicAcceptTosCommand : LogicCommand
    {
        private const int ACCEPTED_TOS_ID = 154; // row of variables.csv

        private int m_version;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_version = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteVInt(this.m_version);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.ACCEPT_TOS;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicAcceptTosCommand::execute (0x10080F2DC)
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (playerAvatar == null)
            {
                return -1;
            }

            if (this.m_version < 0)
            {
                return -2;
            }

            if (this.m_version < playerAvatar.GetVariableById(LogicAcceptTosCommand.ACCEPTED_TOS_ID))
            {
                return -3;
            }

            playerAvatar.SetVariableById(LogicAcceptTosCommand.ACCEPTED_TOS_ID, this.m_version);
            return 0;
        }
    }
}
