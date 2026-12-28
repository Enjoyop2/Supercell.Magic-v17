namespace Supercell.Magic.Logic.Command.Battle
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    /// <summary>The player uses the ability of all troops of a type, or of some units.</summary>
    public sealed class LogicTriggerUnitAbility : LogicCommand
    {
        private LogicArrayList<int> m_gameObjectIds;
        private LogicCharacterData m_characterData;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_gameObjectIds = null;

            if (stream.ReadBoolean())
            {
                int count = stream.ReadVInt();

                if (count > 16)
                {
                    Debugger.Error("Too many items in array decode, var:tmpvar__2");
                }

                this.m_gameObjectIds = new LogicArrayList<int>();

                for (int i = 0; i < count; i++)
                {
                    this.m_gameObjectIds.Add(stream.ReadVInt());
                }
            }

            this.m_characterData = ByteStreamHelper.ReadDataReference(stream, LogicDataType.CHARACTER) as LogicCharacterData;
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteBoolean(this.m_gameObjectIds != null);

            if (this.m_gameObjectIds != null)
            {
                encoder.WriteVInt(this.m_gameObjectIds.Size());

                for (int i = 0; i < this.m_gameObjectIds.Size(); i++)
                {
                    encoder.WriteVInt(this.m_gameObjectIds[i]);
                }
            }

            ByteStreamHelper.WriteDataReference(encoder, this.m_characterData);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.TRIGGER_UNIT_ABILITY;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicTriggerUnitAbility::execute (0x100943264)
            if (this.m_characterData == null && this.m_gameObjectIds == null)
            {
                return -2;
            }

            if (level.GetGameMode().IsBattleOver())
            {
                return -3;
            }

            LogicArrayList<LogicGameObject> characters = level.GetGameObjectManager().GetGameObjects(LogicGameObjectType.CHARACTER);
            int count = 0;

            for (int i = 0; i < characters.Size(); i++)
            {
                LogicCharacter character = (LogicCharacter) characters[i];
                bool isWanted = this.m_characterData != null
                    ? character.GetCharacterData() == this.m_characterData
                    : this.m_gameObjectIds.IndexOf(character.GetGlobalID()) != -1 && character.GetSpawnDelay() <= 0;

                if (isWanted && character.GetHitpointComponent().GetTeam() == 0 && character.IsAlive() && (!character.GetRecalled() || character.GetValue394()))
                {
                    character.ActivateSpecialAbility(true, false);
                    count += 1;
                }
            }

            return count >= 1 ? 0 : -1;
        }

        public override LogicJSONObject GetJSONForReplay()
        {
            LogicJSONObject jsonObject = base.GetJSONForReplay();

            if (this.m_characterData != null)
            {
                jsonObject.Put("d", new LogicJSONNumber(this.m_characterData.GetGlobalID()));
            }
            else if (this.m_gameObjectIds != null)
            {
                LogicJSONArray idArray = new LogicJSONArray();

                for (int i = 0; i < this.m_gameObjectIds.Size(); i++)
                {
                    idArray.Add(new LogicJSONNumber(this.m_gameObjectIds[i]));
                }

                jsonObject.Put("e", idArray);
            }

            return jsonObject;
        }

        public override void LoadFromJSON(LogicJSONObject jsonRoot)
        {
            base.LoadFromJSON(jsonRoot);

            if (jsonRoot.GetJSONNumber("d") != null)
            {
                this.m_characterData = LogicJSONHelper.GetDataFromObject(jsonRoot, "d", LogicDataType.CHARACTER, null) as LogicCharacterData;
            }
            else
            {
                LogicJSONArray idArray = jsonRoot.GetJSONArray("e");

                if (idArray != null)
                {
                    this.m_gameObjectIds = new LogicArrayList<int>();

                    for (int i = 0; i < idArray.Size(); i++)
                    {
                        LogicJSONNumber idNumber = idArray.GetJSONNumber(i);

                        if (idNumber != null)
                        {
                            this.m_gameObjectIds.Add(idNumber.GetIntValue());
                        }
                    }
                }
            }
        }
    }
}
