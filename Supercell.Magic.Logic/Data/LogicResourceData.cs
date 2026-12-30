using System;

using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Debug;

namespace Supercell.Magic.Logic.Data
{
	public class LogicResourceData : LogicData
	{
		private string s_resourceIconExportName;
		private string s_hudInstanceName;
		private string s_capFullTID;
		private string s_bundleIconExportName;

		private int i_stealLimitMid;
		private int i_stealLimitBig;
		private int i_textRed;
		private int i_textGreen;
		private int i_textBlue;
		private int i_villageType;

		private bool b_premiumCurrency;
		private bool b_uncapped;
		private bool b_bankedResource;
		private bool b_warResource;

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

		public LogicResourceData GetWarResourceReferenceData()
		{
			return b_warResource ? m_resourceReferenceData : null;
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

				if (data.b_bankedResource && data.m_resourceReferenceData == this)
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
			return b_bankedResource;
		}

		public bool IsUncapped()
		{
			return b_uncapped;
		}

		public LogicEffectData GetCollectEffect()
		{
			return m_collectEffect;
		}

		public string GetResourceIconExportName()
		{
			return s_resourceIconExportName;
		}

		public LogicEffectData GetStealEffect()
		{
			return m_stealEffect;
		}

		public int GetStealLimitMid()
		{
			return i_stealLimitMid;
		}

		public LogicEffectData GetStealEffectMid()
		{
			return m_stealEffectMid;
		}

		public int GetStealLimitBig()
		{
			return i_stealLimitBig;
		}

		public LogicEffectData GetStealEffectBig()
		{
			return m_stealEffectBig;
		}

		/// <summary>The resources a village produces and spends: no gems, war loot, treasury, capital or uncapped event resources.</summary>
		public bool IsNormalResource()
		{
			return !b_premiumCurrency && !b_uncapped && !b_bankedResource && !b_warResource &&
				   !IsCapitalResource();
		}

		public bool IsCapitalResource()
		{
			return GetName().StartsWith("Capital", StringComparison.Ordinal);
		}

		public bool IsPremiumCurrency()
		{
			return b_premiumCurrency;
		}

		public string GetHudInstanceName()
		{
			return s_hudInstanceName;
		}

		public string GetCapFullTID()
		{
			return s_capFullTID;
		}

		public int GetTextRed()
		{
			return i_textRed;
		}

		public int GetTextGreen()
		{
			return i_textGreen;
		}

		public int GetTextBlue()
		{
			return i_textBlue;
		}

		public string GetBundleIconExportName()
		{
			return s_bundleIconExportName;
		}

		public int GetVillageType()
		{
			return i_villageType;
		}
	}
}