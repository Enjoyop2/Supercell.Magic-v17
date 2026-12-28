namespace Supercell.Magic.Logic.Command.Battle
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Battle;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Json;

    /// <summary>The player chooses what brings the troops of the clan castle: a siege machine of the castle (0), nothing (1) or an own siege machine.</summary>
    public sealed class LogicSetAllianceUnitDeploymentMethodCommand : LogicCommand
    {
        private int m_method;
        private int m_siegeMachineIndex;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_method = stream.ReadInt();
            this.m_siegeMachineIndex = stream.ReadInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteInt(this.m_method);
            encoder.WriteInt(this.m_siegeMachineIndex);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SET_ALLIANCE_UNIT_DEPLOYMENT_METHOD;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicSetAllianceUnitDeploymentMethodCommand::execute (0x1008E5FBC)
            if (level == null)
            {
                return -1;
            }

            if (level.GetVillageType() != 0)
            {
                return -10;
            }

            if (level.GetState() != 5)
            {
                LogicBattleLog battleLog = level.GetBattleLog();

                if (battleLog == null || battleLog.GetValue456() != null || battleLog.GetCastedAllianceUnits().Size() > 0)
                {
                    return -9;
                }
            }

            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (playerAvatar == null)
            {
                return -2;
            }

            bool allianceUnits = false;
            LogicCombatItemData siegeMachineData = null;

            if (this.m_method == 0)
            {
                if (this.m_siegeMachineIndex >= playerAvatar.GetAllianceCastleUsedSiegeMachineCapacity())
                {
                    return -2;
                }
            }
            else if (this.m_method == 1)
            {
                if (playerAvatar.GetAllianceCastleUsedCapacity() <= 0)
                {
                    return -2;
                }

                allianceUnits = true;
            }
            else
            {
                siegeMachineData = LogicGamePlayUtil.GetOwnedSiegeMachineFromAllianceDeploymentMethod(playerAvatar, this.m_method);

                if (siegeMachineData == null)
                {
                    return -2;
                }
            }

            playerAvatar.SetAllianceUnitDeploymentMethod(this.m_method, this.m_siegeMachineIndex);
            level.GetGameListener().AllianceUnitDeploymentMethodChanged(allianceUnits, siegeMachineData);
            return 0;
        }

        public override LogicJSONObject GetJSONForReplay()
        {
            LogicJSONObject jsonObject = base.GetJSONForReplay();

            jsonObject.Put("m", new LogicJSONNumber(this.m_method));
            jsonObject.Put("s", new LogicJSONNumber(this.m_siegeMachineIndex));

            return jsonObject;
        }

        public override void LoadFromJSON(LogicJSONObject jsonRoot)
        {
            base.LoadFromJSON(jsonRoot);
            this.m_method = LogicJSONHelper.GetInt(jsonRoot, "m", -1);
            this.m_siegeMachineIndex = LogicJSONHelper.GetInt(jsonRoot, "s", -1);
        }
    }
}
