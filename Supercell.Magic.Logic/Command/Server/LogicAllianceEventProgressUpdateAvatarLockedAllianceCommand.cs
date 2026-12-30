using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Command.Server
{
	/// <summary>The clan that the player helps in the event of the clan, as long as the event lasts.</summary>
	public sealed class LogicAllianceEventProgressUpdateAvatarLockedAllianceCommand : LogicServerCommand
	{
		private long m_allianceId;
		private bool b_locked;
		private int i_eventId;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_allianceId = stream.ReadVLong();
			b_locked = stream.ReadBoolean();
			i_eventId = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteVLong(m_allianceId);
			encoder.WriteBoolean(b_locked);
			encoder.WriteVInt(i_eventId);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.ALLIANCE_EVENT_PROGRESS_UPDATE_AVATAR_LOCKED_ALLIANCE;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicAllianceEventProgressUpdateAvatarLockedAllianceCommand::execute (0x100977F34)
			if (level == null)
			{
				return -1;
			}

			if (level.GetState() != 1)
			{
				return -2;
			}

			LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

			if (playerAvatar == null)
			{
				return -3;
			}

			playerAvatar.SetLockedAllianceId(b_locked ? (LogicLong)m_allianceId : null);
			playerAvatar.SetLockedEventId(b_locked ? i_eventId : -1);
			return 0;
		}
	}
}