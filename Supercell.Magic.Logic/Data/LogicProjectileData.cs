using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Debug;

namespace Supercell.Magic.Logic.Data
{
	public class LogicProjectileData : LogicGameObjectData
	{
		private bool
			b_trackTarget,
			b_allowSkinOverride,
			b_randomHitPositionOnCharacters,
			b_smallRandomHitPositionOnBuildings,
			b_hitSpellInheritAffectType,
			b_useNormalizeLenghtFix,
			b_smoothDamage,
			b_returningProjectile,
			b_hasBunkerTroops,
			b_hitsGroundAndAir,
			b_pullTarget,
			b_scaleDamageByDistance;

		private int
			i_startOffset,
			i_speed,
			i_slowdownDefensePercent,
			i_hitSpellLevel,
			i_fixedTravelTime,
			i_damageDelay,
			i_targetPosRandomRadius,
			i_maxTravelTime,
			i_stopToTargetTime,
			i_penetratingHitBoxWidth,
			i_maxHitBuildings,
			i_maxHitObjects,
			i_maxBounceDistance,
			i_retargetRadius,
			i_retargetTimer;

		private LogicSpellData m_hitSpellData;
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

		public bool GetAllowSkinOverride() =>
			b_allowSkinOverride;

		public string GetRopeShoot() =>
			m_value232.GetRopeShoot();

		public string GetRopePull() =>
			m_value232.GetRopePull();

		public LogicSpellData GetHitSpell() =>
			m_hitSpellData;

		public LogicEffectData GetEffect() =>
			m_value232.GetEffect();

		public LogicEffectData GetDestroyedEffect() =>
			m_value232.GetDestroyedEffect();

		public LogicEffectData GetBounceEffect() =>
			m_value232.GetBounceEffect();

		public LogicParticleEmitterData GetParticleEmiter() =>
			m_value232.GetParticleEmiter();

		public string GetSwf() =>
			m_value232.GetSwf();

		public string GetExportName() =>
			m_value232.GetExportName();

		public string GetShadowSWF() =>
			m_value232.GetShadowSWF();

		public string GetShadowExportName() =>
			m_value232.GetShadowExportName();

		public int GetStartHeight() =>
			m_value232.GetStartHeight();

		public int GetStartOffset() =>
			i_startOffset;

		public int GetSpeed() =>
			i_speed;

		public int GetScale() =>
			m_value232.GetScale();

		public int GetSlowdownDefensePercent() =>
			i_slowdownDefensePercent;

		public int GetHitSpellLevel() =>
			i_hitSpellLevel;

		public int GetBallisticHeight() =>
			m_value232.GetBallisticHeight();

		public int GetTrajectoryStyle() =>
			m_value232.GetTrajectoryStyle();

		public int GetFixedTravelTime() =>
			i_fixedTravelTime;

		public int GetDamageDelay() =>
			i_damageDelay;

		public int GetTargetPosRandomRadius() =>
			i_targetPosRandomRadius;

		public bool IsBallistic() =>
			m_value232.IsBallistic();

		public bool GetPlayOnce() =>
			m_value232.GetPlayOnce();

		public bool GetUseRotate() =>
			m_value232.GetUseRotate();

		public bool GetUseTopLayer() =>
			m_value232.GetUseTopLayer();

		public bool GetTrackTarget() =>
			b_trackTarget;

		public bool GetScaleTimeline() =>
			m_value232.GetScaleTimeline();

		public bool GetDirectionFrame() =>
			m_value232.GetDirectionFrame();

		public bool GetRandomHitPositionOnCharacters() =>
			b_randomHitPositionOnCharacters;

		public bool GetSmallRandomHitPositionOnBuildings() =>
			b_smallRandomHitPositionOnBuildings;

		public bool GetHitSpellInheritAffectType() =>
			b_hitSpellInheritAffectType;

		public int GetMaxTravelTime() =>
			i_maxTravelTime;

		public bool GetUseNormalizeLenghtFix() =>
			b_useNormalizeLenghtFix;

		public int GetStopToTargetTime() =>
			i_stopToTargetTime;

		public bool GetSmoothDamage() =>
			b_smoothDamage;

		public int GetPenetratingHitBoxWidth() =>
			i_penetratingHitBoxWidth;

		public int GetMaxHitBuildings() =>
			i_maxHitBuildings;

		public int GetMaxHitObjects() =>
			i_maxHitObjects;

		public bool GetReturningProjectile() =>
			b_returningProjectile;

		public bool HasBunkerTroops() =>
			b_hasBunkerTroops;

		public bool GetHitsGroundAndAir() =>
			b_hitsGroundAndAir;

		public bool GetPullTarget() =>
			b_pullTarget;

		public bool GetScaleDamageByDistance() =>
			b_scaleDamageByDistance;

		/// <summary>The square of the longest distance to the next target of a bounce.</summary>
		public int GetMaxBounceDistance() =>
			i_maxBounceDistance;

		public int GetRetargetRadius() =>
			i_retargetRadius;

		public int GetRetargetTimer() =>
			i_retargetTimer;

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