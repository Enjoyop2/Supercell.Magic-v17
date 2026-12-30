using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	/// <summary>Buys a scenery for gems.</summary>
	public sealed class LogicPurchaseVillageBackgroundCommand : LogicCommand
	{
		private LogicVillageBackgroundData m_backgroundData;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_backgroundData = ByteStreamHelper.ReadDataReference(stream, LogicDataType.VILLAGE_BACKGROUND) as LogicVillageBackgroundData;
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			ByteStreamHelper.WriteDataReference(encoder, m_backgroundData);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.PURCHASE_VILLAGE_BACKGROUND;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicPurchaseVillageBackgroundCommand::execute (0x1008A805C)
			if (m_backgroundData == null)
			{
				return -1;
			}

			if (!m_backgroundData.IsPlayerBackground())
			{
				return -2;
			}

			int price = m_backgroundData.GetDiamondPurchasePrice(level.GetCalendar());

			if (price < 1)
			{
				return -3;
			}

			if (level.HasVillageBackground(m_backgroundData, false))
			{
				return -4;
			}

			LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

			if (!playerAvatar.HasEnoughDiamonds(price, true, level))
			{
				return -5;
			}

			playerAvatar.UseDiamonds(price);
			playerAvatar.GetChangeListener().DiamondPurchaseMade(26, m_backgroundData.GetGlobalID(), 0, price, level.GetVillageType());
			level.AddVillageBackground(m_backgroundData);
			level.GetGameListener().OnVillageBackgroundPurchased(m_backgroundData);
			return 0;
		}
	}
}