using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Offer
{
	public class LogicDeliverableResource : LogicDeliverable
	{
		private LogicResourceData m_resourceData;
		private int m_resourceAmount;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			m_resourceAmount = stream.ReadVInt();
			m_resourceData = (LogicResourceData)ByteStreamHelper.ReadDataReference(stream, LogicDataType.RESOURCE);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteVInt(m_resourceAmount);
			ByteStreamHelper.WriteDataReference(encoder, m_resourceData);
		}

		public override void WriteToJSON(LogicJSONObject jsonObject)
		{
			base.WriteToJSON(jsonObject);

			LogicJSONHelper.SetLogicData(jsonObject, "resource", m_resourceData);
			jsonObject.Put("resourceAmount", new LogicJSONNumber(m_resourceAmount));
		}

		public override void ReadFromJSON(LogicJSONObject jsonObject)
		{
			base.ReadFromJSON(jsonObject);

			m_resourceData = (LogicResourceData)LogicJSONHelper.GetLogicData(jsonObject, "resource");
			m_resourceAmount = LogicJSONHelper.GetInt(jsonObject, "resourceAmount");
		}

		public override int GetDeliverableType()
		{
			return 1;
		}

		public override bool Deliver(LogicLevel level)
		{
			if (IsRevoke())
			{
				return LogicRevokeHelper.RevokeResources(level, m_resourceData, m_resourceAmount);
			}

			if (m_resourceData.IsPremiumCurrency())
			{
				return false;
			}

			LogicClientAvatar avatar = (LogicClientAvatar)level.GetHomeOwnerAvatar();

			if (m_resourceData == LogicDataTables.GetCapitalResourceData())
			{
				avatar.AddCapitalResource(m_resourceAmount);
			}
			else if (m_resourceData.IsUncapped())
			{
				if (GetMaxDeliverableResourceAmount(level) < m_resourceAmount)
				{
					return false;
				}

				avatar.CommodityCountChangeHelper(0, m_resourceData, m_resourceAmount);
			}
			else
			{
				int count = avatar.GetResourceCount(m_resourceData) + m_resourceAmount;

				avatar.SetResourceCount(m_resourceData, count);
				avatar.GetChangeListener().CommodityCountChanged(0, m_resourceData, count);
			}

			return true;
		}

		public override bool CanBeDeliver(LogicLevel level, bool checkLimits)
		{
			if (m_resourceData.IsPremiumCurrency())
			{
				return false;
			}

			return IsRevoke() || !checkLimits && !m_resourceData.IsUncapped() || GetMaxDeliverableResourceAmount(level) >= m_resourceAmount;
		}

		/// <summary>The part that fits below the limit of the player. Medals and event resources have limits of their own.</summary>
		public int GetMaxDeliverableResourceAmount(LogicLevel level)
		{
			LogicAvatar avatar = level.GetHomeOwnerAvatar();
			int count = avatar.GetResourceCount(m_resourceData);
			int maxCount = GetUncappedResourceLimit();

			if (maxCount != 0)
			{
				return LogicMath.Clamp(maxCount - count, 0, m_resourceAmount);
			}

			return LogicMath.Min(avatar.GetResourceCap(m_resourceData) - count, m_resourceAmount);
		}

		private int GetUncappedResourceLimit()
		{
			LogicGlobals globals = LogicDataTables.GetGlobals();

			if (!m_resourceData.IsUncapped())
				return 0;
			if (m_resourceData == LogicDataTables.GetMedalsData())
				return globals.GetMaxMedals();
			if (m_resourceData == LogicDataTables.GetCapitalRewardData())
				return globals.GetMaxCapitalReward();
			if (m_resourceData == LogicDataTables.GetEventTokenData())
				return globals.GetProgressTrackEventTokenMaxAmount();
			if (m_resourceData == LogicDataTables.GetSourElixirData())
				return globals.GetProgressTrackEventResourceMaxAmount();

			return 0;
		}

		public override LogicDeliverableBundle Compensate(LogicLevel level)
		{
			if (!m_resourceData.IsUncapped())
			{
				return null;
			}

			LogicDeliverableBundle bundle = new LogicDeliverableBundle();
			int amount = GetMaxDeliverableResourceAmount(level);
			int overflow = m_resourceAmount - amount;

			bundle.AddResources(m_resourceData, amount);

			if (overflow >= 1)
			{
				LogicDeliverableDiamonds diamonds = new LogicDeliverableDiamonds();

				diamonds.SetResourceData(LogicDataTables.GetDiamondsData());
				diamonds.SetSource(0);

				if (m_resourceData == LogicDataTables.GetMedalsData())
				{
					diamonds.SetResourceAmount(LogicDataTables.GetGlobals().GetMedalsConvertedToGems(overflow));
					diamonds.SetSource(12);
				}
				else if (m_resourceData == LogicDataTables.GetCapitalRewardData())
				{
					diamonds.SetResourceAmount(LogicDataTables.GetGlobals().GetCapitalRewardConvertedToGems(overflow));
					diamonds.SetSource(16);
				}

				bundle.AddDeliverable(diamonds);
			}

			return bundle;
		}

		public override bool IsRevokable()
		{
			return true;
		}

		public override LogicData GetData()
		{
			return m_resourceData;
		}

		public LogicResourceData GetResourceData()
		{
			return m_resourceData;
		}

		public void SetResourceData(LogicResourceData data)
		{
			m_resourceData = data;
		}

		public int GetResourceAmount()
		{
			return m_resourceAmount;
		}

		public void SetResourceAmount(int value)
		{
			m_resourceAmount = value;
		}
	}
}