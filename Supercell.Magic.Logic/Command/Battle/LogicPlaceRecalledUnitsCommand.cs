using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Command.Battle
{
	/// <summary>The player places the units again that a recall spell took back.</summary>
	public sealed class LogicPlaceRecalledUnitsCommand : LogicCommand
	{
		private int m_y;
		private bool m_value12;
		private int m_index;
		private int m_x;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_y = stream.ReadVInt();
			m_value12 = stream.ReadBoolean();
			m_index = stream.ReadVInt();
			m_x = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteVInt(m_y);
			encoder.WriteBoolean(m_value12);
			encoder.WriteVInt(m_index);
			encoder.WriteVInt(m_x);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.PLACE_RECALLED_UNITS;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicPlaceRecalledUnitsCommand::execute (0x1008A2AA8)
			if (!level.IsReadyForAttack())
			{
				return -1;
			}

			if (!level.GetTileMap().IsPassablePathFinder(m_x >> 8, m_y >> 8))
			{
				return -2;
			}

			if (!level.GetTileMap().IsValidAttackPos(m_x >> 9, m_y >> 9))
			{
				return -3;
			}

			LogicArrayList<LogicArrayList<LogicCharacter>> recalledUnitLists = level.GetGameObjectManager().GetRecalledUnitLists(m_value12);

			if (m_index < 0 || m_index >= recalledUnitLists.Size())
			{
				return -4;
			}

			LogicArrayList<LogicCharacter> units = recalledUnitLists[m_index];

			if (units.Size() == 0)
			{
				return -5;
			}

			for (int i = 0; i < units.Size(); i++)
			{
				if (!units[i].GetRecalled() || units[i].GetValue394())
				{
					return -6;
				}
			}

			for (int i = 0; i < units.Size(); i++)
			{
				units[i].SetInitialPosition(m_x, m_y);
				units[i].DeployRecalled(128 * (i + 1));

				if (i == 0)
				{
					units[i].GetListener().PlayEffect(LogicDataTables.GetEffectByName("RecallRedeployAuraTop", null));
				}
			}

			units.Clear();
			return 0;
		}

		public override LogicJSONObject GetJSONForReplay()
		{
			LogicJSONObject jsonObject = new LogicJSONObject();

			jsonObject.Put("base", base.GetJSONForReplay());
			jsonObject.Put("a", new LogicJSONBoolean(m_value12));
			jsonObject.Put("i", new LogicJSONNumber(m_index));
			jsonObject.Put("x", new LogicJSONNumber(m_x));
			jsonObject.Put("y", new LogicJSONNumber(m_y));

			return jsonObject;
		}

		public override void LoadFromJSON(LogicJSONObject jsonRoot)
		{
			LogicJSONObject baseObject = jsonRoot.GetJSONObject("base");

			if (baseObject == null)
			{
				Debugger.Error("Replay LogicPlaceRecalledUnitsCommand load failed! Base missing!");
			}

			base.LoadFromJSON(baseObject);
			m_value12 = LogicJSONHelper.GetBool(jsonRoot, "a");
			m_index = LogicJSONHelper.GetInt(jsonRoot, "i", 0);
			m_x = LogicJSONHelper.GetInt(jsonRoot, "x", 0);
			m_y = LogicJSONHelper.GetInt(jsonRoot, "y", 0);
		}
	}
}