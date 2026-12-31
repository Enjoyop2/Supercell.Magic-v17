namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicSetItemSeenCommand : LogicCommand
    {
        private static readonly int[] s_variableFlags = { 1, 8, 16, 4096 };

        private int m_item = -1;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_item = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteVInt(this.m_item);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SET_ITEM_SEEN;
        }

        public override int Execute(LogicLevel level)
        {
            var player = level.GetPlayerAvatar();
            if (player == null)
                return -2;
            if ((uint) this.m_item >= s_variableFlags.Length)
                return -1;

            player.SetVariableFlag(s_variableFlags[this.m_item], true);
            return 0;
        }
    }
}
