using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Json;

namespace Supercell.Magic.Logic.Calendar
{
	/// <summary>v17.360.13 LogicReengagementReducedDifficulty: how many attacks of a returning player meet weaker villages.</summary>
	public class LogicReengagementReducedDifficulty
	{
		private int i_thLevel;
		private int i_reduction1Level;
		private int i_reduction2Levels;
		private int i_reduction3Levels;
		private int i_reduction4Levels;

		public void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteVInt(i_reduction2Levels);
			encoder.WriteVInt(i_reduction4Levels);
			encoder.WriteVInt(i_reduction3Levels);
			encoder.WriteVInt(i_reduction1Level);
			encoder.WriteVInt(i_thLevel);
		}

		public void Decode(ByteStream stream)
		{
			i_reduction2Levels = stream.ReadVInt();
			i_reduction4Levels = stream.ReadVInt();
			i_reduction3Levels = stream.ReadVInt();
			i_reduction1Level = stream.ReadVInt();
			i_thLevel = stream.ReadVInt();
		}

		public void Load(LogicJSONObject jsonObject)
		{
			i_thLevel = LogicJSONHelper.GetInt(jsonObject, "thLevel", 0);
			i_reduction1Level = LogicJSONHelper.GetInt(jsonObject, "reduction1Level", 0);
			i_reduction2Levels = LogicJSONHelper.GetInt(jsonObject, "reduction2Levels", 0);
			i_reduction3Levels = LogicJSONHelper.GetInt(jsonObject, "reduction3Levels", 0);
			i_reduction4Levels = LogicJSONHelper.GetInt(jsonObject, "reduction4Levels", 0);
		}

		public LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = new LogicJSONObject();

			jsonObject.Put("thLevel", new LogicJSONNumber(i_thLevel));
			jsonObject.Put("reduction1Level", new LogicJSONNumber(i_reduction1Level));
			jsonObject.Put("reduction2Levels", new LogicJSONNumber(i_reduction2Levels));
			jsonObject.Put("reduction3Levels", new LogicJSONNumber(i_reduction3Levels));
			jsonObject.Put("reduction4Levels", new LogicJSONNumber(i_reduction4Levels));

			return jsonObject;
		}

		public int GetThLevel()
		{
			return i_thLevel;
		}

		public int GetAttackCount()
		{
			return i_reduction1Level + i_reduction2Levels + i_reduction3Levels + i_reduction4Levels;
		}
	}
}