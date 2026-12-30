using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Manager;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Server
{
	/// <summary>The answer to a claimed reward of the event of the clan.</summary>
	public sealed class LogicAllianceEventProgressClaimRewardCommand : LogicServerCommand
	{
		private bool b_success;
		private int i_eventId;
		private int i_tierIndex;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			b_success = stream.ReadBoolean();
			i_eventId = stream.ReadVInt();
			i_tierIndex = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteBoolean(b_success);
			encoder.WriteVInt(i_eventId);
			encoder.WriteVInt(i_tierIndex);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.ALLIANCE_EVENT_PROGRESS_CLAIM_REWARD;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicAllianceEventProgressClaimRewardCommand::execute (0x1009758E4)
			if (level == null)
			{
				return -1;
			}

			if (level.GetState() != 1)
			{
				return -2;
			}

			if (!b_success)
			{
				LogicClanProgressEventUtil.ClaimRewardFailed(level, i_eventId, i_tierIndex);
				return 0;
			}

			if (level.GetEventRewardTrackManager() == null)
			{
				return -3;
			}

			LogicEventRewardTrack track = level.GetEventRewardTrackManager().GetTrack(i_eventId, 0);

			if (track == null)
			{
				return -4;
			}

			if (i_tierIndex < 0 || i_tierIndex >= track.GetTiers().Size())
			{
				return -5;
			}

			LogicEventRewardTrackTier tier = track.GetTiers()[i_tierIndex];

			if (tier == null || tier.GetReward() == null)
			{
				return -6;
			}

			if (!LogicEventRewardTrackUtil.ClaimReward(i_tierIndex, tier.GetProgress(), track, level))
			{
				return -7;
			}

			LogicClanProgressEventUtil.ClaimRewardSuccess(level, i_eventId, tier.GetReward(), i_tierIndex);
			return 0;
		}
	}
}