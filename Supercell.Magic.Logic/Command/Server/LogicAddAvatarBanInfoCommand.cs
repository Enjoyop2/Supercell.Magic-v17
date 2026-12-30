using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Server
{
	/// <summary>The player may not use a part of the game for some time.</summary>
	public sealed class LogicAddAvatarBanInfoCommand : LogicServerCommand
	{
		private int i_id;
		private int i_banType;
		private long m_expirationTime;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			i_id = stream.ReadInt();
			i_banType = stream.ReadInt();
			m_expirationTime = stream.ReadLongLong();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteInt(i_id);
			encoder.WriteInt(i_banType);
			encoder.WriteLongLong(m_expirationTime);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.ADD_AVATAR_BAN_INFO;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicAddAvatarBanInfoCommand::execute (0x100973A4C)
			LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

			if (playerAvatar == null)
			{
				return -1;
			}

			playerAvatar.AddBanType(i_id, i_banType, m_expirationTime);
			return 0;
		}
	}
}