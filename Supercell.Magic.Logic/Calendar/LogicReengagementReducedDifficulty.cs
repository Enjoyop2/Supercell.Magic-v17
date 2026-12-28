namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Json;

    /// <summary>v17.360.13 LogicReengagementReducedDifficulty: how many attacks of a returning player meet weaker villages.</summary>
    public class LogicReengagementReducedDifficulty
    {
        private int m_thLevel;
        private int m_reduction1Level;
        private int m_reduction2Levels;
        private int m_reduction3Levels;
        private int m_reduction4Levels;

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteVInt(this.m_reduction2Levels);
            encoder.WriteVInt(this.m_reduction4Levels);
            encoder.WriteVInt(this.m_reduction3Levels);
            encoder.WriteVInt(this.m_reduction1Level);
            encoder.WriteVInt(this.m_thLevel);
        }

        public void Decode(ByteStream stream)
        {
            this.m_reduction2Levels = stream.ReadVInt();
            this.m_reduction4Levels = stream.ReadVInt();
            this.m_reduction3Levels = stream.ReadVInt();
            this.m_reduction1Level = stream.ReadVInt();
            this.m_thLevel = stream.ReadVInt();
        }

        public void Load(LogicJSONObject jsonObject)
        {
            this.m_thLevel = LogicJSONHelper.GetInt(jsonObject, "thLevel", 0);
            this.m_reduction1Level = LogicJSONHelper.GetInt(jsonObject, "reduction1Level", 0);
            this.m_reduction2Levels = LogicJSONHelper.GetInt(jsonObject, "reduction2Levels", 0);
            this.m_reduction3Levels = LogicJSONHelper.GetInt(jsonObject, "reduction3Levels", 0);
            this.m_reduction4Levels = LogicJSONHelper.GetInt(jsonObject, "reduction4Levels", 0);
        }

        public LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = new LogicJSONObject();

            jsonObject.Put("thLevel", new LogicJSONNumber(this.m_thLevel));
            jsonObject.Put("reduction1Level", new LogicJSONNumber(this.m_reduction1Level));
            jsonObject.Put("reduction2Levels", new LogicJSONNumber(this.m_reduction2Levels));
            jsonObject.Put("reduction3Levels", new LogicJSONNumber(this.m_reduction3Levels));
            jsonObject.Put("reduction4Levels", new LogicJSONNumber(this.m_reduction4Levels));

            return jsonObject;
        }

        public int GetThLevel()
        {
            return this.m_thLevel;
        }

        public int GetAttackCount()
        {
            return this.m_reduction1Level + this.m_reduction2Levels + this.m_reduction3Levels + this.m_reduction4Levels;
        }
    }
}
