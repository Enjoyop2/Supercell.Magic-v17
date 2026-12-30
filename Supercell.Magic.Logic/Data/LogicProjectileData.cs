using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Debug;

namespace Supercell.Magic.Logic.Data
{
	public class LogicProjectileData : LogicGameObjectData
	{
		private LogicSpellData m_hitSpellData;
		private int m_startOffset;
		private int m_speed;
		private int m_slowdownDefensePercent;
		private int m_hitSpellLevel;
		private int m_fixedTravelTime;
		private int m_damageDelay;
		private int m_targetPosRandomRadius;
		private bool m_trackTarget;
		private bool m_allowSkinOverride;
		private bool m_randomHitPositionOnCharacters;
		private bool m_smallRandomHitPositionOnBuildings;
		private bool m_hitSpellInheritAffectType;
		private int m_maxTravelTime;
		private bool m_useNormalizeLenghtFix;
		private int m_stopToTargetTime;
		private bool m_smoothDamage;
		private int m_penetratingHitBoxWidth;
		private int m_maxHitBuildings;
		private int m_maxHitObjects;
		private bool m_returningProjectile;
		private bool m_hasBunkerTroops;
		private bool m_hitsGroundAndAir;
		private bool m_pullTarget;
		private bool m_scaleDamageByDistance;
		private int m_maxBounceDistance;
		private int m_retargetRadius;
		private int m_retargetTimer;
		private readonly LogicProjectileVisData m_value232;

		public LogicProjectileData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// 0x100a61190 embeds the visual reader at +232 and sets its owner at +336.
			m_value232 = new LogicProjectileVisData(row, table, this);
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			m_startOffset = GetIntegerValue("StartOffset", 0);
			m_randomHitPositionOnCharacters = GetBooleanValue("RandomHitPositionOnCharacters", 0);
			m_smallRandomHitPositionOnBuildings = GetBooleanValue("SmallRandomHitPositionOnBuildings", 0);
			m_speed = (GetIntegerValue("Speed", 0) << 9) / 100;
			m_slowdownDefensePercent = GetIntegerValue("SlowdownDefencePercent", 0);
			m_hitSpellData = LogicDataTables.GetSpellByName(GetValue("HitSpell", 0), this);

			if (m_hitSpellData != null)
			{
				m_hitSpellLevel = GetIntegerValue("HitSpellLevel", 0) - 1;
				m_hitSpellInheritAffectType = GetBooleanValue("HitSpellInheritAffectType", 0);
			}

			m_trackTarget = GetBooleanValue("DontTrackTarget", 0) ^ true;
			m_fixedTravelTime = GetIntegerValue("FixedTravelTime", 0);
			m_maxTravelTime = GetIntegerValue("MaxTravelTime", 0);
			m_damageDelay = GetIntegerValue("DamageDelay", 0);
			m_targetPosRandomRadius = GetIntegerValue("TargetPosRandomRadius", 0);
			m_useNormalizeLenghtFix = GetBooleanValue("UseNormalizeLenghtFix", 0);
			m_stopToTargetTime = GetIntegerValue("StopToTargetTime", 0);

			int maxBounceDistance = GetIntegerValue("MaxBounceDistance", 0);

			m_maxBounceDistance = (maxBounceDistance << 9) / 100;

			if (maxBounceDistance > 9042)
			{
				Debugger.Warning(GetName() + ": MaxBounceDistance too big");
				m_maxBounceDistance = 0x7FFFFFFF;
			}
			else if (maxBounceDistance > 0)
			{
				m_maxBounceDistance *= m_maxBounceDistance;
			}

			m_smoothDamage = GetBooleanValue("SmoothDamage", 0);
			m_penetratingHitBoxWidth = (GetIntegerValue("PenetratingHitBoxWidth", 0) << 9) / 100;
			m_maxHitBuildings = GetIntegerValue("MaxHitBuildings", 0);
			m_maxHitObjects = GetIntegerValue("MaxHitObjects", 0);
			m_returningProjectile = GetBooleanValue("ReturningProjectile", 0);

			if (m_trackTarget)
			{
				m_retargetRadius = (GetIntegerValue("RetargetRadius", 0) << 9) / 100;

				if (m_retargetRadius > 0)
				{
					m_retargetTimer = GetIntegerValue("RetargetTimer", 0);
				}
			}

			// Native getCSVRow (0x100a142ac) resolves the current table row for both readers.
			m_value232.SetCSVRow(m_row);
			m_value232.CreateReferences();

			m_hasBunkerTroops = GetBooleanValue("HasBunkerTroops", 0);
			m_hitsGroundAndAir = GetBooleanValue("HitsGroundAndAir", 0);
			m_allowSkinOverride = GetBooleanValue("AllowSkinOverride", 0);
			m_pullTarget = GetBooleanValue("PullTarget", 0);
			m_scaleDamageByDistance = GetBooleanValue("ScaleDamageByDistance", 0);
		}

		public bool GetAllowSkinOverride()
		{
			return m_allowSkinOverride;
		}

		public string GetRopeShoot()
		{
			return m_value232.GetRopeShoot();
		}

		public string GetRopePull()
		{
			return m_value232.GetRopePull();
		}

		public LogicSpellData GetHitSpell()
		{
			return m_hitSpellData;
		}

		public LogicEffectData GetEffect()
		{
			return m_value232.GetEffect();
		}

		public LogicEffectData GetDestroyedEffect()
		{
			return m_value232.GetDestroyedEffect();
		}

		public LogicEffectData GetBounceEffect()
		{
			return m_value232.GetBounceEffect();
		}

		public LogicParticleEmitterData GetParticleEmiter()
		{
			return m_value232.GetParticleEmiter();
		}

		public string GetSwf()
		{
			return m_value232.GetSwf();
		}

		public string GetExportName()
		{
			return m_value232.GetExportName();
		}

		public string GetShadowSWF()
		{
			return m_value232.GetShadowSWF();
		}

		public string GetShadowExportName()
		{
			return m_value232.GetShadowExportName();
		}

		public int GetStartHeight()
		{
			return m_value232.GetStartHeight();
		}

		public int GetStartOffset()
		{
			return m_startOffset;
		}

		public int GetSpeed()
		{
			return m_speed;
		}

		public int GetScale()
		{
			return m_value232.GetScale();
		}

		public int GetSlowdownDefensePercent()
		{
			return m_slowdownDefensePercent;
		}

		public int GetHitSpellLevel()
		{
			return m_hitSpellLevel;
		}

		public int GetBallisticHeight()
		{
			return m_value232.GetBallisticHeight();
		}

		public int GetTrajectoryStyle()
		{
			return m_value232.GetTrajectoryStyle();
		}

		public int GetFixedTravelTime()
		{
			return m_fixedTravelTime;
		}

		public int GetDamageDelay()
		{
			return m_damageDelay;
		}

		public int GetTargetPosRandomRadius()
		{
			return m_targetPosRandomRadius;
		}

		public bool IsBallistic()
		{
			return m_value232.IsBallistic();
		}

		public bool GetPlayOnce()
		{
			return m_value232.GetPlayOnce();
		}

		public bool GetUseRotate()
		{
			return m_value232.GetUseRotate();
		}

		public bool GetUseTopLayer()
		{
			return m_value232.GetUseTopLayer();
		}

		public bool GetTrackTarget()
		{
			return m_trackTarget;
		}

		public bool GetScaleTimeline()
		{
			return m_value232.GetScaleTimeline();
		}

		public bool GetDirectionFrame()
		{
			return m_value232.GetDirectionFrame();
		}

		public bool GetRandomHitPositionOnCharacters()
		{
			return m_randomHitPositionOnCharacters;
		}

		public bool GetSmallRandomHitPositionOnBuildings()
		{
			return m_smallRandomHitPositionOnBuildings;
		}

		public bool GetHitSpellInheritAffectType()
		{
			return m_hitSpellInheritAffectType;
		}

		public int GetMaxTravelTime()
		{
			return m_maxTravelTime;
		}

		public bool GetUseNormalizeLenghtFix()
		{
			return m_useNormalizeLenghtFix;
		}

		public int GetStopToTargetTime()
		{
			return m_stopToTargetTime;
		}

		public bool GetSmoothDamage()
		{
			return m_smoothDamage;
		}

		public int GetPenetratingHitBoxWidth()
		{
			return m_penetratingHitBoxWidth;
		}

		public int GetMaxHitBuildings()
		{
			return m_maxHitBuildings;
		}

		public int GetMaxHitObjects()
		{
			return m_maxHitObjects;
		}

		public bool GetReturningProjectile()
		{
			return m_returningProjectile;
		}

		public bool HasBunkerTroops()
		{
			return m_hasBunkerTroops;
		}

		public bool GetHitsGroundAndAir()
		{
			return m_hitsGroundAndAir;
		}

		public bool GetPullTarget()
		{
			return m_pullTarget;
		}

		public bool GetScaleDamageByDistance()
		{
			return m_scaleDamageByDistance;
		}

		/// <summary>The square of the longest distance to the next target of a bounce.</summary>
		public int GetMaxBounceDistance()
		{
			return m_maxBounceDistance;
		}

		public int GetRetargetRadius()
		{
			return m_retargetRadius;
		}

		public int GetRetargetTimer()
		{
			return m_retargetTimer;
		}

		public int GetDamageFalloffMin(int damageBoostPercent)
		{
			if (!m_smoothDamage)
			{
				return -1;
			}

			if (m_hitSpellData == null)
			{
				return 0;
			}

			int damage = m_hitSpellData.GetDamage(m_hitSpellLevel);

			return damageBoostPercent != 0 ? damage * damageBoostPercent / 100 + damage : damage;
		}
	}
}