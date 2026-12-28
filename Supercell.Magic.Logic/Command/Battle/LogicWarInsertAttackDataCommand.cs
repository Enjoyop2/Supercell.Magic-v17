namespace Supercell.Magic.Logic.Command.Battle
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    /// <summary>
    ///     Puts the hidden towers, the traps and the clan castle units into a clan war, Legend League or raid attack. Nothing can be placed before.
    /// </summary>
    public sealed class LogicWarInsertAttackDataCommand : LogicCommand
    {
        private const int MAX_COUNT = 1000;

        private LogicJSONArray m_buildings;
        private LogicJSONArray m_traps;
        private LogicArrayList<LogicUnitSlot> m_castleUnits;

        public override void Destruct()
        {
            base.Destruct();

            this.m_buildings = null;
            this.m_traps = null;
            this.m_castleUnits = null;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.WAR_INSERT_ATTACK_DATA;
        }

        /// <summary>An attack takes the data that the level has kept since it was loaded, only a replay needs those of the command.</summary>
        public override int Execute(LogicLevel level)
        {
            int matchType = level.GetMatchType();

            if (matchType != 5 && matchType != 10 && matchType != 13)
            {
                return -4;
            }

            if (level.GetState() != 5)
            {
                if (level.GetState() != 2)
                {
                    Debugger.Error("Invalid state to run command for attack data");
                    return -3;
                }

                this.m_buildings = level.RemoveWarBuildings();
                this.m_traps = level.RemoveWarTraps();
                this.m_castleUnits = level.RemoveWarCastleUnits();
            }

            level.AddHiddenGameObjects(this.m_buildings, this.m_traps);

            if (this.m_castleUnits != null)
            {
                LogicAvatar homeOwnerAvatar = level.GetHomeOwnerAvatar();

                for (int i = 0; i < this.m_castleUnits.Size(); i++)
                {
                    LogicUnitSlot slot = this.m_castleUnits[i];
                    homeOwnerAvatar.SetAllianceUnitCount((LogicCombatItemData) slot.GetData(), slot.GetLevel(), slot.GetCount());
                }
            }

            level.GetComponentManager().AddAvatarAllianceUnitsToCastle();
            level.RefreshBuildingCounts();
            level.SetReadyForAttack(true);

            return 0;
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            LogicWarInsertAttackDataCommand.EncodeArray(encoder, this.m_buildings);
            LogicWarInsertAttackDataCommand.EncodeArray(encoder, this.m_traps);

            if (this.m_castleUnits != null)
            {
                encoder.WriteInt(this.m_castleUnits.Size());

                for (int i = 0; i < this.m_castleUnits.Size(); i++)
                {
                    this.m_castleUnits[i].Encode(encoder);
                }
            }
            else
            {
                encoder.WriteInt(-1);
            }

            base.Encode(encoder);
        }

        private static void EncodeArray(ChecksumEncoder encoder, LogicJSONArray array)
        {
            if (array != null)
            {
                encoder.WriteInt(array.Size());
                encoder.WriteString(LogicJSONParser.CreateJSONString(array, 1024));
            }
            else
            {
                encoder.WriteInt(-1);
            }
        }

        public override void Decode(ByteStream stream)
        {
            this.m_buildings = LogicWarInsertAttackDataCommand.DecodeArray(stream, "Decode failure. Too many buildings for war attack");
            this.m_traps = LogicWarInsertAttackDataCommand.DecodeArray(stream, "Decode failure. Too many traps for war attack");

            int unitCount = stream.ReadInt();

            if (unitCount >= 0)
            {
                if (unitCount >= LogicWarInsertAttackDataCommand.MAX_COUNT)
                {
                    Debugger.Error("Decode failure. Too many clan units for war attack");
                }

                this.m_castleUnits = new LogicArrayList<LogicUnitSlot>(unitCount);

                for (int i = 0; i < unitCount; i++)
                {
                    LogicUnitSlot slot = new LogicUnitSlot(null, 0, 0);
                    slot.Decode(stream);
                    this.m_castleUnits.Add(slot);
                }
            }

            base.Decode(stream);
        }

        private static LogicJSONArray DecodeArray(ByteStream stream, string error)
        {
            int count = stream.ReadInt();

            if (count < 0)
            {
                return null;
            }

            if (count >= LogicWarInsertAttackDataCommand.MAX_COUNT)
            {
                Debugger.Error(error);
            }

            string json = stream.ReadString(900000);
            return json != null ? LogicJSONParser.ParseArray(json) : null;
        }

        public override LogicJSONObject GetJSONForReplay()
        {
            LogicJSONObject jsonObject = base.GetJSONForReplay();

            if (this.m_buildings != null)
            {
                jsonObject.Put("bu", this.m_buildings);
            }

            if (this.m_traps != null)
            {
                jsonObject.Put("tr", this.m_traps);
            }

            LogicJSONArray unitArray = new LogicJSONArray();

            for (int i = 0; this.m_castleUnits != null && i < this.m_castleUnits.Size(); i++)
            {
                if (this.m_castleUnits[i].GetCount() != 0)
                {
                    LogicJSONObject unitObject = new LogicJSONObject();
                    this.m_castleUnits[i].WriteToJSON(unitObject);
                    unitArray.Add(unitObject);
                }
            }

            jsonObject.Put("au", unitArray);

            return jsonObject;
        }

        public override void LoadFromJSON(LogicJSONObject jsonRoot)
        {
            base.LoadFromJSON(jsonRoot);

            this.m_buildings = jsonRoot.GetJSONArray("bu");
            this.m_traps = jsonRoot.GetJSONArray("tr");
            this.m_castleUnits = new LogicArrayList<LogicUnitSlot>();

            LogicJSONArray unitArray = jsonRoot.GetJSONArray("au");

            for (int i = 0; unitArray != null && i < unitArray.Size(); i++)
            {
                LogicUnitSlot slot = new LogicUnitSlot(null, 0, 0);
                slot.ReadFromJSON(unitArray.GetJSONObject(i));
                this.m_castleUnits.Add(slot);
            }
        }
    }
}
