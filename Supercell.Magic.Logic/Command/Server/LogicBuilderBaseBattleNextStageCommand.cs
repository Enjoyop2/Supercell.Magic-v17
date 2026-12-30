using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Json;

namespace Supercell.Magic.Logic.Command.Server
{
	/// <summary>Brings the second stage of the Builder Base that the player attacks.</summary>
	public sealed class LogicBuilderBaseBattleNextStageCommand : LogicServerCommand
	{
		private string s_uncompressedHomeJson;

		private LogicCompressedString m_value32;
		private int i_stage;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_value32 = null;

			if (stream.ReadBoolean())
			{
				m_value32 = new LogicCompressedString();
				m_value32.Decode(stream);
			}

			i_stage = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteBoolean(m_value32 != null);
			m_value32?.Encode(encoder);

			encoder.WriteVInt(i_stage);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.BUILDER_BASE_BATTLE_NEXT_STAGE;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicBuilderBaseBattleNextStageCommand::execute (0x100983CF0)
			if (level.GetVillageType() != 1)
			{
				return -1;
			}

			if (!level.IsInCombatState())
			{
				return -2;
			}

			if (level.GetGameMode().GetValue84() < 0)
				return -7;
			if (i_stage < 1)
				return -3;
			if (!level.IsStageUnlocked(1, i_stage))
				return -4;
			if (i_stage != level.GetStage() + 1)
				return -5;

			string json = s_uncompressedHomeJson ?? m_value32?.Uncompress();
			LogicJSONObject home = json != null ? LogicJSONParser.ParseObject(json) : null;

			if (home == null)
				return -6;

			level.GetGameMode().LoadNextStageAttack(home);
			return 0;
		}

		public void SetUncompressedHomeJson(string value)
		{
			s_uncompressedHomeJson = value;
		}

		public override void LoadFromJSON(LogicJSONObject jsonRoot)
		{
			base.LoadFromJSON(jsonRoot);

			i_stage = LogicJSONHelper.GetInt(jsonRoot, "s", 0);

			string homeJson = LogicJSONHelper.GetString(jsonRoot, "data");
			s_uncompressedHomeJson = homeJson.Length != 0 ? homeJson : null;
		}

		public override LogicJSONObject GetJSONForReplay()
		{
			LogicJSONObject jsonObject = base.GetJSONForReplay();
			jsonObject.Put("s", new LogicJSONNumber(i_stage));

			string homeJson = s_uncompressedHomeJson ?? m_value32?.Uncompress();

			if (homeJson != null)
			{
				jsonObject.Put("data", new LogicJSONString(homeJson));
			}

			return jsonObject;
		}
	}
}