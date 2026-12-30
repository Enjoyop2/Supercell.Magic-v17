using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Message.Alliance;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Command.Server
{
	/// <summary>A member of the clan has changed the own house in the Clan Capital.</summary>
	public sealed class LogicUpdateHousePartsCommand : LogicServerCommand
	{
		private AllianceDistrictCapitalHouseData m_houseData;
		private int i_value32;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_houseData = new AllianceDistrictCapitalHouseData();
			m_houseData.Decode(stream);

			i_value32 = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			m_houseData.Encode(encoder);
			encoder.WriteVInt(i_value32);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.UPDATE_HOUSE_PARTS;
		}

		public override bool IsCapitalDistrictEditModeCommand()
		{
			return true;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicUpdateHousePartsCommand::execute (0x1009A6C0C)
			if (m_houseData == null)
			{
				return -1;
			}

			LogicArrayList<LogicData> parts = m_houseData.GetValue8();

			for (int i = 0; i < parts.Size(); i++)
			{
				if (parts[i] != null && ((LogicBuildingPartData)parts[i]).GetLayout() != LogicDataTables.GetCapitalHousePartLayout())
				{
					return -2;
				}
			}

			return level.RefreshCapitalPlayerHouse(m_houseData, i_value32) ? 0 : -3;
		}
	}
}