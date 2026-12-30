using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Offer
{
	public class LogicOffer
	{
		private readonly LogicLevel m_level;
		private readonly LogicOfferConfiguration m_configuration;

		private LogicDeliverableBundle m_deliverableBundle;

		private bool b_available;
		private int i_state;
		private int i_payCount;
		private int i_activationTimestamp;

		public LogicOffer(LogicOfferConfiguration configuration, LogicLevel level)
		{
			m_configuration = configuration;
			m_level = level;
		}

		public LogicOfferConfiguration GetConfiguration()
		{
			return m_configuration;
		}

		public int GetUid()
		{
			return m_configuration.GetUid();
		}

		public int GetOriginalId() => LogicOfferConfiguration.ToOriginalId(GetUid());
		public int GetBillingPackageGlobalId() => m_configuration.GetBillingPackage()?.GetGlobalID() ?? 0;

		public bool IsChronosOffer()
		{
			return LogicOfferConfiguration.IsChronosOfferUid(m_configuration.GetUid());
		}

		public bool IsScidExclusiveOffer()
		{
			return m_configuration.IsScidExclusive();
		}

		/// <summary>What <see cref="CheckAvailable" /> said at the last refresh.</summary>
		public bool IsAvailable()
		{
			return b_available;
		}

		public int GetState()
		{
			return i_state;
		}

		public void SetState(int value)
		{
			i_state = value;
		}

		public void Purchase(int count)
		{
			i_payCount += count;
		}

		public int GetRemainingNumberAvailable()
		{
			return LogicMath.Max(0, m_configuration.GetAmountCanBePurchased() - i_payCount);
		}

		/// <summary>The deliverables of the refreshed offer with the amounts of this player.</summary>
		public LogicDeliverableBundle GetDeliverableBundle()
		{
			return m_deliverableBundle;
		}

		public bool ContainsPass()
		{
			return m_deliverableBundle != null &&
				   (m_deliverableBundle.HasDeliverableWithType(10) || m_deliverableBundle.HasDeliverableWithType(14) ||
					m_deliverableBundle.HasDeliverableWithType(18) || m_deliverableBundle.HasDeliverableWithType(22));
		}

		public int GetSecondsToStart()
		{
			if (!m_configuration.IsTimed())
			{
				return 0x7FFFFFFF;
			}

			if (m_configuration.GetAvailableSeconds() > 0)
			{
				return 0;
			}

			return LogicMath.Max(0, m_configuration.GetStartTime() - m_level.GetGameMode().GetCurrentTime());
		}

		public int GetSecondsLeft()
		{
			if (!m_configuration.IsTimed())
			{
				return 0x7FFFFFFF;
			}

			int endTime = m_configuration.GetAvailableSeconds() < 1
				? m_configuration.GetEndTime()
				: i_activationTimestamp + m_configuration.GetAvailableSeconds();

			return LogicMath.Max(0, endTime - m_level.GetGameMode().GetCurrentTime());
		}

		public bool CheckAvailable(bool ignoreTime)
		{
			if (m_level.GetState() != 1)
			{
				return false;
			}

			LogicClientAvatar playerAvatar = m_level.GetPlayerAvatar();

			if (playerAvatar == null)
			{
				return false;
			}

			// A refund can leave the player with a debt. Only gems and gift cards are for sale then.
			if (!m_configuration.IsGemShopOffer() && playerAvatar.GetDiamonds() < 0)
			{
				LogicBillingPackageData billingPackageData = m_configuration.GetBillingPackage();

				if (billingPackageData == null || !billingPackageData.IsGiftCard())
				{
					return false;
				}
			}

			if (i_state == -1 || !m_level.GetMissionManager().IsTutorialCompleted() || !m_configuration.IsEnabled())
			{
				return false;
			}

			int amountCanBePurchased = m_configuration.GetAmountCanBePurchased();

			if (amountCanBePurchased >= 1 && amountCanBePurchased <= i_payCount)
			{
				return false;
			}

			if (!m_configuration.IsAvailableAtTownHall(playerAvatar.GetTownHallLevel(), playerAvatar.GetVillage2TownHallLevel()))
			{
				return false;
			}

			if (m_configuration.GetLinkedPackageId() != 0)
			{
				LogicOfferManager offerManager = m_level.GetOfferManager();

				if (offerManager.GetLinkedPackagesBoughtOut(m_configuration.GetLinkedPackageId()) || !offerManager.IsEarliestAvailableLinkedPackage(this))
				{
					return false;
				}
			}

			if (!AreDeliverablesAvailable())
			{
				return false;
			}

			if (ignoreTime || !m_configuration.IsTimed())
			{
				return true;
			}

			int availableSeconds = m_configuration.GetAvailableSeconds();

			if (availableSeconds > 0)
			{
				return i_activationTimestamp < 1 || GetSecondsLeft() >= 1;
			}

			return availableSeconds != 0 || GetSecondsToStart() <= 0 && GetSecondsLeft() >= 1;
		}

		private bool AreDeliverablesAvailable()
		{
			for (int i = 0; m_deliverableBundle != null && i < m_deliverableBundle.GetDeliverableCount(); i++)
			{
				LogicDeliverable deliverable = m_deliverableBundle.GetDeliverable(i);
				int count = 0;

				// Several copies of one building in a bundle need a free slot each.
				if (deliverable.GetDeliverableType() == 2)
				{
					for (int j = 0; j < i; j++)
					{
						if (m_deliverableBundle.GetDeliverable(j).GetData() == deliverable.GetData())
						{
							count += 1;
						}
					}
				}

				if (!deliverable.IsAvailable(m_level, count))
				{
					return false;
				}
			}

			return true;
		}

		public void RefreshStatus()
		{
			m_deliverableBundle = null;

			if (m_level.GetHomeOwnerAvatar() is LogicClientAvatar homeOwnerAvatar)
			{
				m_deliverableBundle = (LogicDeliverableBundle)m_configuration.GetDeliverableBundle()?.CloneFinal(homeOwnerAvatar);
			}

			b_available = CheckAvailable(false);

			if (b_available && m_configuration.GetAvailableSeconds() >= 1 && i_activationTimestamp == 0)
			{
				i_activationTimestamp = m_level.GetGameMode().GetCurrentTime();
			}
		}

		public LogicJSONObject Save()
		{
			if (i_payCount <= 0 && i_activationTimestamp < 1)
			{
				return null;
			}

			LogicJSONObject jsonObject = new LogicJSONObject();

			jsonObject.Put("data", new LogicJSONNumber(m_configuration.GetUid()));
			jsonObject.Put("pc", new LogicJSONNumber(i_payCount));

			if (i_activationTimestamp != 0)
			{
				jsonObject.Put("at", new LogicJSONNumber(i_activationTimestamp));
			}

			if (m_configuration.GetImpressionId() != 1)
			{
				jsonObject.Put("ii", new LogicJSONNumber(m_configuration.GetImpressionId()));
			}

			return jsonObject;
		}

		/// <summary>The purchases of an earlier round of the offer do not count for the current one.</summary>
		public void Load(LogicJSONObject jsonObject)
		{
			if (LogicJSONHelper.GetInt(jsonObject, "ii", 1) == m_configuration.GetImpressionId())
			{
				i_payCount = LogicJSONHelper.GetInt(jsonObject, "pc", 0);
				i_activationTimestamp = LogicJSONHelper.GetInt(jsonObject, "at", 0);
			}
		}
	}
}