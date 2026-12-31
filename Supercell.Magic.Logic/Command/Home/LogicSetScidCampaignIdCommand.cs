namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicSetScidCampaignIdCommand : LogicCommand
    {
        private int m_campaignId = -1;
        private int m_type = -1;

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
