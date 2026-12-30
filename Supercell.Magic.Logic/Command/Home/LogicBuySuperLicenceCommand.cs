using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Unit;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	/// <summary>Buys a super licence with a resource or a potion.</summary>
	public sealed class LogicBuySuperLicenceCommand : LogicCommand
	{
		private const int PAY_WITH_RESOURCE = 0;
		private const int PAY_WITH_BOOSTER = 2;

		private int i_payType;
		private LogicSuperLicenceData m_licenceData;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			i_payType = stream.ReadVInt();
			m_licenceData = (LogicSuperLicenceData)ByteStreamHelper.ReadDataReference(stream, LogicDataType.SUPER_LICENCE);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteVInt(i_payType);
			ByteStreamHelper.WriteDataReference(encoder, m_licenceData);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.BUY_SUPER_LICENCE;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicBuySuperLicenceCommand::execute (0x100836CE4)
			LogicSuperLicencesManager superLicencesManager = level.GetSuperLicencesManager();

			if (superLicencesManager.HasActiveLicence(m_licenceData))
			{
				return -1;
			}

			if (superLicencesManager.CanBeActivatedFromEvent(m_licenceData) != null)
			{
				return -2;
			}

			if (!superLicencesManager.MeetsLicenceUnlockRestriction(m_licenceData))
			{
				return -3;
			}

			if (superLicencesManager.GetActiveLicenceCount() >= superLicencesManager.GetMaxActiveLicences())
			{
				return -4;
			}

			if (!m_licenceData.IsEnabled(level.GetCalendar()))
			{
				return -5;
			}

			if (!superLicencesManager.MeetsTrainedItemRestriction(m_licenceData))
			{
				return -6;
			}

			LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

			if (i_payType == LogicBuySuperLicenceCommand.PAY_WITH_BOOSTER)
			{
				LogicBoosterData booster = m_licenceData.GetBooster();

				if (!playerAvatar.HasEnoughBoosters(booster, 1, true, level))
				{
					return -8;
				}

				playerAvatar.CommodityCountChangeHelper(0, booster, -1);
			}
			else if (i_payType == LogicBuySuperLicenceCommand.PAY_WITH_RESOURCE)
			{
				int cost = superLicencesManager.GetCost(m_licenceData);

				if (!playerAvatar.HasEnoughResources(m_licenceData.GetResource(), cost, true, this, false))
				{
					return -7;
				}

				playerAvatar.CommodityCountChangeHelper(0, m_licenceData.GetResource(), -cost);
			}
			else
			{
				return -9;
			}

			superLicencesManager.AddLicence(m_licenceData);

			if (level.GetLiveGlobalManager().IsArmyLoadoutsEnabled())
			{
				level.ApplyActiveArmyLoadout(false);
			}

			return 0;
		}
	}
}