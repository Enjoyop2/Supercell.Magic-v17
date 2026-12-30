using System;

using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Debug;

namespace Supercell.Magic.Logic.Data
{
	public class LogicResourceData : LogicData
	{
		private string m_resourceIconExportName;
		private string m_hudInstanceName;
		private string m_capFullTID;
		private string m_bundleIconExportName;

		private int m_stealLimitMid;
		private int m_stealLimitBig;
		private int m_textRed;
		private int m_textGreen;
		private int m_textBlue;
		private int m_villageType;

		private bool m_premiumCurrency;
		private bool m_uncapped;
		private bool m_bankedResource;
		private bool m_warResource;

		private LogicEffectData m_collectEffect;
		private LogicEffectData m_stealEffect;
		private LogicResourceData m_resourceReferenceData;
		private LogicEffectData m_stealEffectMid;
		private LogicEffectData m_stealEffectBig;

		public LogicResourceData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicResourceData.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			m_stealEffect = LogicDataTables.GetEffectByName(GetValue("StealEffect", 0), this);
			m_collectEffect = LogicDataTables.GetEffectByName(GetValue("CollectEffect", 0), this);

			m_resourceIconExportName = GetValue("ResourceIconExportName", 0);
			m_stealLimitMid = GetIntegerValue("StealLimitMid", 0);
			m_stealEffectMid = LogicDataTables.GetEffectByName(GetValue("StealEffectMid", 0), this);
			m_stealLimitBig = GetIntegerValue("StealLimitBig", 0);
			m_stealEffectBig = LogicDataTables.GetEffectByName(GetValue("StealEffectBig", 0), this);
			m_premiumCurrency = GetBooleanValue("PremiumCurrency", 0);
			m_uncapped = GetBooleanValue("Uncapped", 0);
			m_hudInstanceName = GetValue("HudInstanceName", 0);
			m_capFullTID = GetValue("CapFullTID", 0);
			m_textRed = GetIntegerValue("TextRed", 0);
			m_textGreen = GetIntegerValue("TextGreen", 0);
			m_textBlue = GetIntegerValue("TextBlue", 0);
			m_bundleIconExportName = GetValue("BundleIconExportName", 0);
			m_villageType = GetIntegerValue("VillageType", 0);

			if ((uint)m_villageType >= 4)
			{
				Debugger.Warning("invalid VillageType: " + m_villageType + " for " + GetName());
			}

			string warRefResource = GetValue("WarRefResource", 0);

			if (warRefResource.Length > 0)
			{
				m_resourceReferenceData = LogicDataTables.GetResourceByName(warRefResource, this);
				m_warResource = true;
			}

			string bankedRefResource = GetValue("BankedRefResource", 0);

			if (bankedRefResource.Length > 0)
			{
				m_resourceReferenceData = LogicDataTables.GetResourceByName(bankedRefResource, this);
				m_bankedResource = true;
			}
		}

		public LogicResourceData GetWarResourceReferenceData()
		{
			return m_warResource ? m_resourceReferenceData : null;
		}

		/// <summary>The resource that a war or banked resource is turned into.</summary>
		public LogicResourceData GetResourceReferenceData()
		{
			return m_resourceReferenceData;
		}

		/// <summary>The resource that saves up a part of this one, or null.</summary>
		public LogicResourceData GetBankedResourceData()
		{
			LogicDataTable table = LogicDataTables.GetTable(LogicDataType.RESOURCE);

			for (int i = 0; i < table.GetItemCount(); i++)
			{
				LogicResourceData data = (LogicResourceData)table.GetItemAt(i);

				if (data.m_bankedResource && data.m_resourceReferenceData == this)
				{
					return data;
				}
			}

			return null;
		}

		public bool IsRemovedFromHomeOwnerWhenLooted()
		{
			return LogicDataTables.GetSourElixirData() != this;
		}

		public bool IsBankedResource()
		{
			return m_bankedResource;
		}

		public bool IsUncapped()
		{
			return m_uncapped;
		}

		public LogicEffectData GetCollectEffect()
		{
			return m_collectEffect;
		}

		public string GetResourceIconExportName()
		{
			return m_resourceIconExportName;
		}

		public LogicEffectData GetStealEffect()
		{
			return m_stealEffect;
		}

		public int GetStealLimitMid()
		{
			return m_stealLimitMid;
		}

		public LogicEffectData GetStealEffectMid()
		{
			return m_stealEffectMid;
		}

		public int GetStealLimitBig()
		{
			return m_stealLimitBig;
		}

		public LogicEffectData GetStealEffectBig()
		{
			return m_stealEffectBig;
		}

		/// <summary>The resources a village produces and spends: no gems, war loot, treasury, capital or uncapped event resources.</summary>
		public bool IsNormalResource()
		{
			return !m_premiumCurrency && !m_uncapped && !m_bankedResource && !m_warResource &&
				   !IsCapitalResource();
		}

		public bool IsCapitalResource()
		{
			return GetName().StartsWith("Capital", StringComparison.Ordinal);
		}

		public bool IsPremiumCurrency()
		{
			return m_premiumCurrency;
		}

		public string GetHudInstanceName()
		{
			return m_hudInstanceName;
		}

		public string GetCapFullTID()
		{
			return m_capFullTID;
		}

		public int GetTextRed()
		{
			return m_textRed;
		}

		public int GetTextGreen()
		{
			return m_textGreen;
		}

		public int GetTextBlue()
		{
			return m_textBlue;
		}

		public string GetBundleIconExportName()
		{
			return m_bundleIconExportName;
		}

		public int GetVillageType()
		{
			return m_villageType;
		}
	}
}