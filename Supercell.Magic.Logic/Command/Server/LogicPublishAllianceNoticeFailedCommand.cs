using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Server
{
	/// <summary>The server did not publish the notice of the clan and gives the gold back.</summary>
	public sealed class LogicPublishAllianceNoticeFailedCommand : LogicServerCommand
	{
		private int m_errorCode;
		private int m_goldCount;

		public int GetErrorCode() => m_errorCode;
		public void SetErrorCode(int value) => m_errorCode = value;

		public int GetGoldCount() => m_goldCount;
		public void SetGoldCount(int value) => m_goldCount = value;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_errorCode = stream.ReadVInt();
			m_goldCount = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteVInt(m_errorCode);
			encoder.WriteVInt(m_goldCount);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.PUBLISH_ALLIANCE_NOTICE_FAILED;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicPublishAllianceNoticeFailedCommand::execute (0x10099CAA8)
			level.GetPlayerAvatar()?.CommodityCountChangeHelper(0, LogicDataTables.GetGoldData(), m_goldCount);
			level.GetGameListener().PublishAllianceNoticeFailed(m_errorCode);
			return 0;
		}
	}
}