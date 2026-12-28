namespace Supercell.Magic.Logic.Command.Battle
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicTriggerHeroAbility : LogicCommand
    {
        private LogicHeroData m_data;

        public override void Decode(ByteStream stream)
        {
            this.m_data = (LogicHeroData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.HERO);
            base.Decode(stream);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            ByteStreamHelper.WriteDataReference(encoder, this.m_data);
            base.Encode(encoder);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.TRIGGER_HERO_ABILITY;
        }

        public override void Destruct()
        {
            base.Destruct();
            this.m_data = null;
        }

        public override int Execute(LogicLevel level)
        {
            if (this.m_data == null)
            {
                return -2;
            }

            if (level.GetGameMode().GetValue84() >= 0)
            {
                return -3;
            }

            LogicArrayList<LogicGameObject> characters = level.GetGameObjectManager().GetGameObjects(LogicGameObjectType.CHARACTER);

            for (int i = 0; i < characters.Size(); i++)
            {
                LogicCharacter character = (LogicCharacter) characters[i];

                if (!character.GetIsClonedUnit() && character.GetData() == this.m_data && character.GetHitpointComponent().GetTeam() == 0)
                {
                    return LogicTriggerHeroAbility.TryUseHeroAbility(character, level) ? 0 : -5;
                }
            }

            return -1;
        }

        /// <summary>A hero that still rides on its pet gets off instead.</summary>
        public static bool TryUseHeroAbility(LogicCharacter character, LogicLevel level)
        {
            if (!character.IsHero() || character.GetIsClonedUnit() || !character.IsAlive() || character.GetRecalled() && !character.GetValue394() ||
                character.GetHitpointComponent().GetTeam() != 0)
            {
                return false;
            }

            if (character.IsValidTarget272())
            {
                return character.EnableHeroSpecialAbility();
            }

            LogicAvatar armyAvatar = LogicNpcAvatar.GetTrainerAvatar(level.GetHomeOwnerAvatar()) ?? (LogicAvatar) level.GetPlayerAvatar();
            LogicPetData petData = armyAvatar?.GetPet((LogicHeroData) character.GetCharacterData(), true);

            if (petData == null || !petData.GetCarriesMaster())
            {
                return false;
            }

            LogicArrayList<LogicGameObject> characters = level.GetGameObjectManager().GetGameObjects(LogicGameObjectType.CHARACTER);
            LogicCharacter pet = null;

            for (int i = 0; i < characters.Size() && pet == null; i++)
            {
                if (characters[i].GetData() == petData && characters[i].GetHitpointComponent().GetTeam() == 0)
                {
                    pet = (LogicCharacter) characters[i];
                }
            }

            if (pet == null || pet.GetRecalled() && !pet.GetValue394())
            {
                return false;
            }

            LogicVector2 position = new LogicVector2();

            if (character.GetTileMap().GetNearestPassablePosition(pet.GetMidX(), pet.GetMidY(), position, 1536))
            {
                character.SetInitialPosition(position.m_x, position.m_y);

                LogicSpellData spellData = petData.GetSpecialAbilitySpell();

                if (spellData != null)
                {
                    character.CastSpell(spellData, petData.GetSpecialAbilityAttribute(pet.GetUpgradeLevel()));
                }
            }

            character.SetSpawnDelay(0);
            return true;
        }

        public override void LoadFromJSON(LogicJSONObject jsonRoot)
        {
            LogicJSONObject baseObject = jsonRoot.GetJSONObject("base");

            if (baseObject == null)
            {
                Debugger.Error("Replay LogicTriggerHeroAbility load failed! Base missing!");
            }

            base.LoadFromJSON(baseObject);

            LogicJSONNumber dataNumber = jsonRoot.GetJSONNumber("d");

            if (dataNumber != null)
            {
                this.m_data = (LogicHeroData) LogicDataTables.GetDataById(dataNumber.GetIntValue(), LogicDataType.HERO);
            }

            if (this.m_data == null)
            {
                Debugger.Error("Replay LogicTriggerHeroAbility load failed! Hero is NULL!");
            }
        }

        public override LogicJSONObject GetJSONForReplay()
        {
            LogicJSONObject jsonObject = new LogicJSONObject();

            jsonObject.Put("base", base.GetJSONForReplay());

            if (this.m_data != null)
            {
                jsonObject.Put("d", new LogicJSONNumber(this.m_data.GetGlobalID()));
            }

            return jsonObject;
        }
    }
}