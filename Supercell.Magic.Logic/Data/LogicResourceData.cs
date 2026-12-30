using System;

using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Debug;

namespace Supercell.Magic.Logic.Data
{
	public class LogicResourceData : LogicData
	{
		private bool
			b_premiumCurrency,
			b_uncapped,
			b_bankedResource,
			b_warResource;

		private int
			i_stealLimitMid,
			i_stealLimitBig,
			i_textRed,
			i_textGreen,
			i_textBlue,
			i_villageType;

		private string
			s_resourceIconExportName,
			s_hudInstanceName,
			s_capFullTID,
			s_bundleIconExportName;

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

			s_resourceIconExportName = GetValue("ResourceIconExportName", 0);
			i_stealLimitMid = GetIntegerValue("StealLimitMid", 0);
			m_stealEffectMid = LogicDataTables.GetEffectByName(GetValue("StealEffectMid", 0), this);
			i_stealLimitBig = GetIntegerValue("StealLimitBig", 0);
			m_stealEffectBig = LogicDataTables.GetEffectByName(GetValue("StealEffectBig", 0), this);
			b_premiumCurrency = GetBooleanValue("PremiumCurrency", 0);
			b_uncapped = GetBooleanValue("Uncapped", 0);
			s_hudInstanceName = GetValue("HudInstanceName", 0);
			s_capFullTID = GetValue("CapFullTID", 0);
			i_textRed = GetIntegerValue("TextRed", 0);
			i_textGreen = GetIntegerValue("TextGreen", 0);
			i_textBlue = GetIntegerValue("TextBlue", 0);
			s_bundleIconExportName = GetValue("BundleIconExportName", 0);
			i_villageType = GetIntegerValue("VillageType", 0);

			if ((uint)i_villageType >= 4)
			{
				Debugger.Warning("invalid VillageType: " + i_villageType + " for " + GetName());
			}

			string warRefResource = GetValue("WarRefResource", 0);

			if (warRefResource.Length > 0)
			{
				m_resourceReferenceData = LogicDataTables.GetResourceByName(warRefResource, this);
				b_warResource = true;
			}

			string bankedRefResource = GetValue("BankedRefResource", 0);

			if (bankedRefResource.Length > 0)
			{
				m_resourceReferenceData = LogicDataTables.GetResourceByName(bankedRefResource, this);
				b_bankedResource = true;
			}
		}

		public LogicResourceData GetWarResourceReferenceData() =>
			b_warResource ? m_resourceReferenceData : null;

		/// <summary>The resource that a war or banked resource is turned into.</summary>
		public LogicResourceData GetResourceReferenceData() =>
			m_resourceReferenceData;

		/// <summary>The resource that saves up a part of this one, or null.</summary>
		public LogicResourceData GetBankedResourceData()
		{
			LogicDataTable table = LogicDataTables.GetTable(LogicDataType.RESOURCE);

			for (int i = 0; i < table.GetItemCount(); i++)
			{
				LogicResourceData data = (LogicResourceData)table.GetItemAt(i);

				if (data.b_bankedResource && data.m_resourceReferenceData == this)
				{
					return data;
				}
			}

			return null;
		}

		public bool IsRemovedFromHomeOwnerWhenLooted() =>
			LogicDataTables.GetSourElixirData() != this;

		public bool IsBankedResource() =>
			b_bankedResource;

		public bool IsUncapped() =>
			b_uncapped;

		public LogicEffectData GetCollectEffect() =>
			m_collectEffect;

		public string GetResourceIconExportName() =>
			s_resourceIconExportName;

		public LogicEffectData GetStealEffect() =>
			m_stealEffect;

		public int GetStealLimitMid() =>
			i_stealLimitMid;

		public LogicEffectData GetStealEffectMid() =>
			m_stealEffectMid;

		public int GetStealLimitBig() =>
			i_stealLimitBig;

		public LogicEffectData GetStealEffectBig() =>
			m_stealEffectBig;

		/// <summary>The resources a village produces and spends: no gems, war loot, treasury, capital or uncapped event resources.</summary>
		public bool IsNormalResource() =>
			!b_premiumCurrency && !b_uncapped && !b_bankedResource && !b_warResource && !IsCapitalResource();

		public bool IsCapitalResource() =>
			GetName().StartsWith("Capital", StringComparison.Ordinal);

		public bool IsPremiumCurrency() =>
			b_premiumCurrency;

		public string GetHudInstanceName() =>
			s_hudInstanceName;

		public string GetCapFullTID() =>
			s_capFullTID;

		public int GetTextRed() =>
			i_textRed;

		public int GetTextGreen() =>
			i_textGreen;

		public int GetTextBlue() =>
			i_textBlue;

		public string GetBundleIconExportName() =>
			s_bundleIconExportName;

		public int GetVillageType() =>
			i_villageType;
	}
}