using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Manager;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicSetAlchemistResourceAmountCommand : LogicCommand
	{
		private int m_amount;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			m_amount = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteVInt(m_amount);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.SET_ALCHEMIST_RESOURCE_AMOUNT;
		}

		public override void Destruct()
		{
			base.Destruct();
		}

		public override int Execute(LogicLevel level)
		{
			if (level.GetVillageType() != 0)
			{
				return -1;
			}

			LogicAlchemistApprentice apprentice = (LogicAlchemistApprentice)level.GetVillagerApprenticeManager().GetApprentice(LogicVillagerApprenticeData.TYPE_ALCHEMIST);

			if (apprentice == null)
			{
				return -3;
			}

			m_amount = LogicMath.Clamp(m_amount, 0, 100);
			apprentice.SetAmountSelected(m_amount);
			return 0;
		}
	}
}