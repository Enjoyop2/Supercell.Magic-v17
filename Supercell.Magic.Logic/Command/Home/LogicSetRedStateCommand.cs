namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicSetRedStateCommand : LogicCommand
    {
        private int m_state;

        public override void Decode(ByteStream stream)
        {
            this.m_state = stream.ReadInt();

            base.Decode(stream);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteInt(this.m_state);

            base.Encode(encoder);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SET_RED_STATE;
        }

        public override int Execute(LogicLevel level)
        {
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            playerAvatar.ClearRedPackageQueryState();
            playerAvatar.SetRedPackageState((this.m_state & 3) | playerAvatar.GetRedPackageState());
            level.GetGameObjectManager().GetTownHall()?.GetListener().RefreshState();
            level.GetGameListener().RefreshRedState();
            return 0;
        }
    }
}
