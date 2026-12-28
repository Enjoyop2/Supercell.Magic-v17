namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>Lets clans find and invite the player.</summary>
    public sealed class LogicSetPlayerAvailableForRecruitingCommand : LogicCommand
    {
        private bool m_available;
        private bool m_recommended;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_available = stream.ReadBoolean();
            this.m_recommended = stream.ReadBoolean();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteBoolean(this.m_available);
            encoder.WriteBoolean(this.m_recommended);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SET_PLAYER_AVAILABLE_FOR_RECRUITING;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicSetPlayerAvailableForRecruitingCommand::execute (0x1008F9D08)
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (playerAvatar == null)
            {
                return -1;
            }

            if (!this.m_available && this.m_recommended)
            {
                return -2;
            }

            if (this.m_available != playerAvatar.GetAvailableForRecruitment())
            {
                playerAvatar.SetRejectedClanInviteCount(0);
                playerAvatar.SetAvailableForRecruitment(this.m_available);
                playerAvatar.GetChangeListener().Slot1000();
            }

            int endTime = this.m_recommended ? level.GetGameMode().GetCurrentTime() + LogicDataTables.GetGlobals().GetRecruitRecommenderOptInSeconds() : 0;

            playerAvatar.SetAvailableInRecruitRecommenderEndTime(endTime);
            playerAvatar.GetChangeListener().Slot1056(endTime);
            level.GetGameListener()?.AvailableForRecruitChanged(this.m_available);
            return 0;
        }
    }
}
