namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>Remembers the last Supercell ID reward campaign.</summary>
    public sealed class LogicSetScidCampaignIdCommand : LogicCommand
    {
        private int m_campaignId;
        private int m_type;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_campaignId = stream.ReadVInt();
            this.m_type = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteVInt(this.m_campaignId);
            encoder.WriteVInt(this.m_type);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SET_SCID_CAMPAIGN_ID;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicSetScidCampaignIdCommand::execute (0x10090012C)
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (playerAvatar == null)
            {
                return -1;
            }

            playerAvatar.SetSCIDRewardsLastCampaignId(this.m_type, this.m_campaignId);
            return 0;
        }
    }
}
