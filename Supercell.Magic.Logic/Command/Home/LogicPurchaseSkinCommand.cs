using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	/// <summary>Buys a skin that an event sells for gems.</summary>
	public sealed class LogicPurchaseSkinCommand : LogicCommand
	{
		private LogicSkinData m_skinData;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_skinData = ByteStreamHelper.ReadDataReference(stream, LogicDataType.SKIN) as LogicSkinData;
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			ByteStreamHelper.WriteDataReference(encoder, m_skinData);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.PURCHASE_SKIN;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicPurchaseSkinCommand::execute (0x1008A6F94)
			if (m_skinData == null)
			{
				return -1;
			}

			if (m_skinData.IsDefaultSkin())
			{
				return -5;
			}

			if (!m_skinData.CanPurchaseWithDiamonds(level.GetCalendar()))
			{
				return -2;
			}

			int price = m_skinData.GetDiamondPurchasePrice(level.GetCalendar());

			if (level.HasSkin(m_skinData))
			{
				return -3;
			}

			LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

			if (!playerAvatar.HasEnoughDiamonds(price, true, level))
			{
				return -4;
			}

			playerAvatar.UseDiamonds(price);
			playerAvatar.GetChangeListener().DiamondPurchaseMade(25, m_skinData.GetGlobalID(), 0, price, level.GetVillageType());
			level.AddSkin(m_skinData);
			level.GetGameListener().OnSkinPurchased(m_skinData);
			return 0;
		}
	}
}