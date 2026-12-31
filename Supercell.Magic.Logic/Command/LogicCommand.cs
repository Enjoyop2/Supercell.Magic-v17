namespace Supercell.Magic.Logic.Command
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;

    public class LogicCommand
    {
        private int m_executeSubTick;

        public LogicCommand()
        {
            this.m_executeSubTick = -1;
        }

        public virtual bool IsServerCommand()
        {
            return false;
        }

        public virtual LogicCommandType GetCommandType()
        {
            return 0;
        }

        public virtual bool IsCapitalDistrictEditModeCommand()
        {
            return false;
        }

        public virtual bool IsPauseResolveCommand()
        {
            return false;
        }

        public virtual void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteVInt(this.m_executeSubTick);
        }

        public virtual void Decode(ByteStream stream)
        {
            this.m_executeSubTick = stream.ReadVInt();
        }

        public virtual int Execute(LogicLevel level)
        {
            return 0;
        }

        public virtual LogicJSONObject GetJSONForReplay()
        {
            LogicJSONObject jsonRoot = new LogicJSONObject();
            jsonRoot.Put("t", new LogicJSONNumber(this.m_executeSubTick));
            return jsonRoot;
        }

        public virtual void LoadFromJSON(LogicJSONObject jsonRoot)
        {
            LogicJSONNumber tickNumber = jsonRoot.GetJSONNumber("t");

            if (tickNumber != null)
            {
                this.m_executeSubTick = tickNumber.GetIntValue();
            }
            else
            {
                Debugger.Error("Replay - Load command from JSON failed! Execute sub tick was not found!");
            }
        }

        public virtual void Destruct()
        {
            this.m_executeSubTick = -1;
        }

        public void SetExecuteSubTick(int tick)
        {
            this.m_executeSubTick = tick;
        }

        public int GetExecuteSubTick()
        {
            return this.m_executeSubTick;
        }
    }
}
