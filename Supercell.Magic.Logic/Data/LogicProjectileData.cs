using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Debug;

namespace Supercell.Magic.Logic.Data
{
	public class LogicProjectileData : LogicGameObjectData
	{
		private LogicSpellData m_hitSpellData;
		private int i_startOffset;
		private int i_speed;
		private int i_slowdownDefensePercent;
		private int i_hitSpellLevel;
		private int i_fixedTravelTime;
		private int i_damageDelay;
		private int i_targetPosRandomRadius;
		private bool b_trackTarget;
		private bool b_allowSkinOverride;
		private bool b_randomHitPositionOnCharacters;
		private bool b_smallRandomHitPositionOnBuildings;
		private bool b_hitSpellInheritAffectType;
		private int i_maxTravelTime;
		private bool b_useNormalizeLenghtFix;
		private int i_stopToTargetTime;
		private bool b_smoothDamage;
		private int i_penetratingHitBoxWidth;
		private int i_maxHitBuildings;
		private int i_maxHitObjects;
		private bool b_returningProjectile;
		private bool b_hasBunkerTroops;
		private bool b_hitsGroundAndAir;
		private bool b_pullTarget;
		private bool b_scaleDamageByDistance;
		private int i_maxBounceDistance;
		private int i_retargetRadius;
		private int i_retargetTimer;
		private readonly LogicProjectileVisData m_value232;

		public LogicProjectileData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// 0x100a61190 embeds the visual reader at +232 and sets its owner at +336.
			m_value232 = new LogicProjectileVisData(row, table, this);
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			i_startOffset = GetIntegerValue("StartOffset", 0);
			b_randomHitPositionOnCharacters = GetBooleanValue("RandomHitPositionOnCharacters", 0);
			b_smallRandomHitPositionOnBuildings = GetBooleanValue("SmallRandomHitPositionOnBuildings", 0);
			i_speed = (GetIntegerValue("Speed", 0) << 9) / 100;
			i_slowdownDefensePercent = GetIntegerValue("SlowdownDefencePercent", 0);
			m_hitSpellData = LogicDataTables.GetSpellByName(GetValue("HitSpell", 0), this);

			if (m_hitSpellData != null)
			{
				i_hitSpellLevel = GetIntegerValue("HitSpellLevel", 0) - 1;
				b_hitSpellInheritAffectType = GetBooleanValue("HitSpellInheritAffectType", 0);
			}

			b_trackTarget = GetBooleanValue("DontTrackTarget", 0) ^ true;
			i_fixedTravelTime = GetIntegerValue("FixedTravelTime", 0);
			i_maxTravelTime = GetIntegerValue("MaxTravelTime", 0);
			i_damageDelay = GetIntegerValue("DamageDelay", 0);
			i_targetPosRandomRadius = GetIntegerValue("TargetPosRandomRadius", 0);
			b_useNormalizeLenghtFix = GetBooleanValue("UseNormalizeLenghtFix", 0);
			i_stopToTargetTime = GetIntegerValue("StopToTargetTime", 0);

			int maxBounceDistance = GetIntegerValue("MaxBounceDistance", 0);

			i_maxBounceDistance = (maxBounceDistance << 9) / 100;

			if (maxBounceDistance > 9042)
			{
				Debugger.Warning(GetName() + ": MaxBounceDistance too big");
				i_maxBounceDistance = 0x7FFFFFFF;
			}
			else if (maxBounceDistance > 0)
			{
				i_maxBounceDistance *= i_maxBounceDistance;
			}

			b_smoothDamage = GetBooleanValue("SmoothDamage", 0);
			i_penetratingHitBoxWidth = (GetIntegerValue("PenetratingHitBoxWidth", 0) << 9) / 100;
			i_maxHitBuildings = GetIntegerValue("MaxHitBuildings", 0);
			i_maxHitObjects = GetIntegerValue("MaxHitObjects", 0);
			b_returningProjectile = GetBooleanValue("ReturningProjectile", 0);

			if (b_trackTarget)
			{
				i_retargetRadius = (GetIntegerValue("RetargetRadius", 0) << 9) / 100;

				if (i_retargetRadius > 0)
				{
					i_retargetTimer = GetIntegerValue("RetargetTimer", 0);
				}
			}

			// Native getCSVRow (0x100a142ac) resolves the current table row for both readers.
			m_value232.SetCSVRow(m_row);
			m_value232.CreateReferences();

			b_hasBunkerTroops = GetBooleanValue("HasBunkerTroops", 0);
			b_hitsGroundAndAir = GetBooleanValue("HitsGroundAndAir", 0);
			b_allowSkinOverride = GetBooleanValue("AllowSkinOverride", 0);
			b_pullTarget = GetBooleanValue("PullTarget", 0);
			b_scaleDamageByDistance = GetBooleanValue("ScaleDamageByDistance", 0);
		}

		public bool GetAllowSkinOverride()
		{
			return b_allowSkinOverride;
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
			return i_startOffset;
		}

		public int GetSpeed()
		{
			return i_speed;
		}

		public int GetScale()
		{
			return m_value232.GetScale();
		}

		public int GetSlowdownDefensePercent()
		{
			return i_slowdownDefensePercent;
		}

		public int GetHitSpellLevel()
		{
			return i_hitSpellLevel;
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
			return i_fixedTravelTime;
		}

		public int GetDamageDelay()
		{
			return i_damageDelay;
		}

		public int GetTargetPosRandomRadius()
		{
			return i_targetPosRandomRadius;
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
			return b_trackTarget;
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
			return b_randomHitPositionOnCharacters;
		}

		public bool GetSmallRandomHitPositionOnBuildings()
		{
			return b_smallRandomHitPositionOnBuildings;
		}

		public bool GetHitSpellInheritAffectType()
		{
			return b_hitSpellInheritAffectType;
		}

		public int GetMaxTravelTime()
		{
			return i_maxTravelTime;
		}

		public bool GetUseNormalizeLenghtFix()
		{
			return b_useNormalizeLenghtFix;
		}

		public int GetStopToTargetTime()
		{
			return i_stopToTargetTime;
		}

		public bool GetSmoothDamage()
		{
			return b_smoothDamage;
		}

		public int GetPenetratingHitBoxWidth()
		{
			return i_penetratingHitBoxWidth;
		}

		public int GetMaxHitBuildings()
		{
			return i_maxHitBuildings;
		}

		public int GetMaxHitObjects()
		{
			return i_maxHitObjects;
		}

		public bool GetReturningProjectile()
		{
			return b_returningProjectile;
		}

		public bool HasBunkerTroops()
		{
			return b_hasBunkerTroops;
		}

		public bool GetHitsGroundAndAir()
		{
			return b_hitsGroundAndAir;
		}

		public bool GetPullTarget()
		{
			return b_pullTarget;
		}

		public bool GetScaleDamageByDistance()
		{
			return b_scaleDamageByDistance;
		}

		/// <summary>The square of the longest distance to the next target of a bounce.</summary>
		public int GetMaxBounceDistance()
		{
			return i_maxBounceDistance;
		}

		public int GetRetargetRadius()
		{
			return i_retargetRadius;
		}

		public int GetRetargetTimer()
		{
			return i_retargetTimer;
		}

		public int GetDamageFalloffMin(int damageBoostPercent)
		{
			if (!b_smoothDamage)
			{
				return -1;
			}

			if (m_hitSpellData == null)
			{
				return 0;
			}

			int damage = m_hitSpellData.GetDamage(i_hitSpellLevel);

			return damageBoostPercent != 0 ? damage * damageBoostPercent / 100 + damage : damage;
		}
	}
}