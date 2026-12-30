using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Worker;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicFreeWorkerCommand : LogicCommand
	{
		private int i_villageType;
		private bool b_value28;
		private LogicCommand m_command;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			b_value28 = stream.ReadBoolean();
			i_villageType = stream.ReadVInt();

			if (stream.ReadBoolean())
			{
				m_command = LogicCommandManager.DecodeCommand(stream);
			}
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteBoolean(b_value28);
			encoder.WriteVInt(i_villageType);
			encoder.WriteBoolean(m_command != null);

			if (m_command != null)
			{
				LogicCommandManager.EncodeCommand(encoder, m_command);
			}
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.FREE_WORKER;
		}

		public override void Destruct()
		{
			base.Destruct();

			if (m_command != null)
			{
				m_command.Destruct();
				m_command = null;
			}
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicFreeWorkerCommand::execute (0x10087C5C0)
			int villageType = i_villageType == -1 ? level.GetVillageType() : i_villageType;

			if (villageType < 0 || villageType > 1)
			{
				return -10;
			}

			// With b_value28 set, Game.i64 looks for the master builder when the building of the sixth builder (Builder6Home) is being geared up.
			// Only the builders of the other village gear up, so that never happens and any builder will do.
			LogicWorkerManager workerManager = level.GetWorkerManagerById(villageType);

			if (workerManager.GetFreeWorkers() != 0 || !workerManager.FinishTaskOfOneWorker())
			{
				return -1;
			}

			if (m_command != null)
			{
				int commandType = (int)m_command.GetCommandType();

				if (commandType >= 5000 && commandType < 7000)
				{
					m_command.Execute(level);
				}
			}

			return 0;
		}
	}
}