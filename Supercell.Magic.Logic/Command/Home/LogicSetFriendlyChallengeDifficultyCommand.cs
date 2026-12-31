namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicSetFriendlyChallengeDifficultyCommand : LogicCommand
    {
        private int m_battleModifierId;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_battleModifierId = stream.ReadInt();
            if (!LogicHomeDataReference.IsValid(this.m_battleModifierId, 91))
                this.m_battleModifierId = 0;
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteInt(this.m_battleModifierId);
        }

        public override int Execute(LogicLevel level)
        {
            var avatar = level?.GetPlayerAvatar();
            if (avatar == null)
                return -1;

            // Zero for normal difficulty.
            avatar.SetVariableById(153, this.m_battleModifierId);
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SET_FRIENDLY_CHALLENGE_DIFFICULTY;
        }
    }
}
