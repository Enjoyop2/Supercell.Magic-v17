using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Json;

namespace Supercell.Magic.Logic.Command.Battle
{
	/// <summary>The player changes the mode of a hero that is not in the battle yet.</summary>
	public sealed class LogicSetHeroModeBattleCommand : LogicCommand
	{
		private LogicHeroData m_heroData;
		private int m_mode;

		public override void Decode(ByteStream stream)
		{
			m_heroData = ByteStreamHelper.ReadDataReference(stream, LogicDataType.HERO) as LogicHeroData;
			m_mode = stream.ReadInt();

			base.Decode(stream);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			ByteStreamHelper.WriteDataReference(encoder, m_heroData);
			encoder.WriteInt(m_mode);

			base.Encode(encoder);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.SET_HERO_MODE_BATTLE;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicSetHeroModeBattleCommand::execute (0x1008EEB88)
			if (level.GetState() != 5 && level.GetState() != 2)
			{
				return -1;
			}

			if (m_heroData == null || !m_heroData.HasHasAltMode() || m_mode < 0 || m_mode > 1)
			{
				return -1;
			}

			if (level.GetBattleLog() == null || level.GetBattleLog().GetDeployedUnitCountByData(m_heroData) > 0)
			{
				return -3;
			}

			LogicAvatar visitorAvatar = level.GetVisitorAvatar();

			int previousMode = visitorAvatar.GetHeroMode(m_heroData);

			if (previousMode == m_mode)
			{
				return -2;
			}

			if (LogicNpcAvatar.GetTrainerAvatar(level.GetHomeOwnerAvatar()) != null && !visitorAvatar.HasPreviousHeroMode(m_heroData))
			{
				visitorAvatar.SetPreviousHeroMode(m_heroData, previousMode);
				visitorAvatar.GetChangeListener().CommodityCountChanged(6, m_heroData, previousMode);
			}

			visitorAvatar.SetHeroMode(m_heroData, m_mode);
			visitorAvatar.GetChangeListener().CommodityCountChanged(3, m_heroData, m_mode);
			level.GetGameListener().AttackUnitsChanged(null);
			return 0;
		}

		public override LogicJSONObject GetJSONForReplay()
		{
			LogicJSONObject jsonObject = base.GetJSONForReplay();

			if (m_heroData != null)
			{
				jsonObject.Put("h", new LogicJSONNumber(m_heroData.GetGlobalID()));
			}

			jsonObject.Put("m", new LogicJSONNumber(m_mode));

			return jsonObject;
		}

		public override void LoadFromJSON(LogicJSONObject jsonRoot)
		{
			base.LoadFromJSON(jsonRoot);
			m_heroData = LogicJSONHelper.GetDataFromObject(jsonRoot, "h", LogicDataType.HERO, null) as LogicHeroData;
			m_mode = LogicJSONHelper.GetInt(jsonRoot, "m", 0);
		}
	}
}