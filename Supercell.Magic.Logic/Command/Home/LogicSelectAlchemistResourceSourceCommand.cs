using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Manager;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicSelectAlchemistResourceSourceCommand : LogicCommand
	{
		private LogicResourceData m_resourceData;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			m_resourceData = (LogicResourceData)ByteStreamHelper.ReadDataReference(stream, LogicDataType.RESOURCE);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			ByteStreamHelper.WriteDataReference(encoder, m_resourceData);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.SELECT_ALCHEMIST_RESOURCE_SOURCE;
		}

		public override void Destruct()
		{
			base.Destruct();
			m_resourceData = null;
		}

		public override int Execute(LogicLevel level)
		{
			if (m_resourceData == null)
			{
				return -2;
			}

			if (level.GetVillageType() != 0)
			{
				return -3;
			}

			LogicAlchemistApprentice apprentice = (LogicAlchemistApprentice)level.GetVillagerApprenticeManager().GetApprentice(LogicVillagerApprenticeData.TYPE_ALCHEMIST);

			if (apprentice == null)
			{
				return -5;
			}

			if (apprentice.GetData().GetMaxSourceResourceBase(m_resourceData) == 0)
			{
				return -6;
			}

			apprentice.SetSourceResource(m_resourceData);
			return 0;
		}
	}
}