using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	/// <summary>Remembers the last Supercell ID reward campaign.</summary>
	public sealed class LogicSetScidCampaignIdCommand : LogicCommand
	{
		private int i_campaignId;
		private int i_type;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			i_campaignId = stream.ReadVInt();
			i_type = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteVInt(i_campaignId);
			encoder.WriteVInt(i_type);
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

			playerAvatar.SetSCIDRewardsLastCampaignId(i_type, i_campaignId);
			return 0;
		}
	}
}