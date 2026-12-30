using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicSellBoosterCommand : LogicCommand
	{
		private LogicBoosterData m_boosterData;
		private int i_count;

		public override void Decode(ByteStream stream)
		{
			m_boosterData = (LogicBoosterData)ByteStreamHelper.ReadDataReference(stream, LogicDataType.BOOSTER);
			i_count = stream.ReadInt();
			base.Decode(stream);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			ByteStreamHelper.WriteDataReference(encoder, m_boosterData);
			encoder.WriteInt(i_count);
			base.Encode(encoder);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.SELL_BOOSTER;
		}

		public override int Execute(LogicLevel level)
		{
			LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

			if (m_boosterData == null || playerAvatar == null || i_count < 1 ||
				!playerAvatar.HasEnoughBoosters(m_boosterData, i_count, false, null))
			{
				return -1;
			}

			playerAvatar.CommodityCountChangeHelper(0, m_boosterData, -i_count);
			// The game pays for one item, however many are sold.
			playerAvatar.AddFreeDiamonds(m_boosterData.GetDiamondValue(), 11);

			return 0;
		}
	}
}