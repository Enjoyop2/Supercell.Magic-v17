using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Server
{
	/// <summary>The server did not publish the notice of the clan and gives the gold back.</summary>
	public sealed class LogicPublishAllianceNoticeFailedCommand : LogicServerCommand
	{
		private int i_errorCode;
		private int i_goldCount;

		public int GetErrorCode() => i_errorCode;
		public void SetErrorCode(int value) => i_errorCode = value;

		public int GetGoldCount() => i_goldCount;
		public void SetGoldCount(int value) => i_goldCount = value;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			i_errorCode = stream.ReadVInt();
			i_goldCount = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteVInt(i_errorCode);
			encoder.WriteVInt(i_goldCount);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.PUBLISH_ALLIANCE_NOTICE_FAILED;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicPublishAllianceNoticeFailedCommand::execute (0x10099CAA8)
			level.GetPlayerAvatar()?.CommodityCountChangeHelper(0, LogicDataTables.GetGoldData(), i_goldCount);
			level.GetGameListener().PublishAllianceNoticeFailed(i_errorCode);
			return 0;
		}
	}
}