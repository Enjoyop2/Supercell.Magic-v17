namespace Supercell.Magic.Logic.GameObject.Listener
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Titan.Math;

    public class LogicGameObjectListener
    {
        public virtual void Destruct()
        {
            // Destruct.
        }

        public virtual void RefreshPositionFromLogic()
        {
            // RefreshPositionFromLogic.
        }

        public virtual void RefreshState()
        {
            // RefreshState.
        }

        public virtual void RandomizeStartingFrame()
        {
            // RandomizeStartingFrame.
        }

        // Character::healed (0x100231FCC), virtual slot +456.
        public virtual void Healed()
        {
        }

        public virtual void Damaged()
        {
            // Damaged.
        }

        public virtual void ResourcesCollected(LogicResourceData data, int count, bool unk)
        {
            // ResourcesCollected.
        }

        public virtual void RefreshResourceCount()
        {
            // RefreshResourceCount.
        }

        public virtual void XpGained(int count)
        {
            // XpGained.
        }

        public virtual void LoadedFromJSON()
        {
            // XpGained.
        }

        public virtual void MapUnlocked()
        {
            // MapUnlocked.
        }

        public virtual void ExtraCharacterReceivedFromAlliance(LogicCharacterData character, int upgradeLevel)
        {
            // ExtraCharacterReceivedFromAlliance.
        }

        public virtual void ExtraCharacterAdded(LogicCharacterData character, LogicBuilding baseBuilding)
        {
            // ExtraCharacterAdded.
        }

        public virtual void CancelNotification()
        {
            // CancelNotification.
        }

        public virtual void UnitRemoved(LogicCombatItemData data)
        {
            // UnitRemoved.
        }

        public virtual void PlayEffect(LogicEffectData data)
        {
            // PlayEffect.
        }

        public virtual void PlayEffect(LogicEffectData data, int offsetX, int offsetY)
        {
            // PlayEffect.
        }

        public virtual void PlayEffect(LogicEffectData data, int value)
        {
        }

        public virtual void PlayTargetedEffect(LogicEffectData data, LogicGameObject target, int value)
        {
        }

        public virtual void StopEffectsWithTarget(LogicEffectData data, LogicGameObject target)
        {
        }

        public virtual void OnAttack(int index)
        {
        }

        public virtual void PlayEffect(LogicEffectData data, LogicVector2 position, int value)
        {
        }

        // Character and GameObject listener virtuals (0x101722A18, 0x101724300).
        public virtual void PlayEffect(LogicEffectData data, in (int x, int y, int z) position, int value)
        {
        }

        public virtual void PlayAttachedEffect(LogicEffectData data, int value)
        {
        }

        public virtual void PlayAttachedEffect(LogicEffectData data, int scaleX, int scaleY, int value)
        {
        }

        public virtual void StopEffects(LogicEffectData data)
        {
        }

        public virtual void StopAllEffects()
        {
        }

        public virtual void FadeOutAllEffects(int time)
        {
        }

        public virtual void OnDeploy()
        {
        }

        public virtual void OnAbilityTrigger()
        {
        }

        public virtual void OnAbilityStart()
        {
        }

        public virtual void OnAbilityEnd()
        {
        }

        public virtual void OnSpecialAbilityPreActivated(LogicSpecialAbilityData data, int level)
        {
        }

        public virtual void OnSpecialAbilityPreDeactivated(LogicSpecialAbilityData data, int level)
        {
        }

        public virtual void OnSpecialAbilityActivated(LogicSpecialAbilityData data, int level)
        {
        }

        public virtual void OnSpecialAbilityDeactivated(LogicSpecialAbilityData data, int level, bool canActivate)
        {
        }

        public virtual void OnRecalled()
        {
        }

        public virtual void OnRecallDeploy()
        {
        }

        public virtual LogicEffectData GetAbilityEffect()
        {
            return null;
        }

        public virtual LogicEffectData GetAbilityActivationEffect()
        {
            return null;
        }

        public virtual void PlayTargetedEffect(LogicEffectData data, LogicGameObject gameObject, LogicVector2 target)
        {
            // PlayTargetedEffect.
        }

        public virtual void SpottedEnemy()
        {
            // SpottedEnemy.
        }

        public virtual void ExtraCharacterRemoveAll()
        {
            // ExtraCharacterRemoveAll.
        }

        /// <summary>A member of the clan has paid for this object of the Clan Capital.</summary>
        public virtual void Slot808(string name, int value)
        {
            // Slot808.
        }
    }
}