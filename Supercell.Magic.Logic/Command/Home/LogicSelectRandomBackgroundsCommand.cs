using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Command.Home
{
	/// <summary>Chooses the sceneries that a village shows at random.</summary>
	public sealed class LogicSelectRandomBackgroundsCommand : LogicCommand
	{
		private const int MAX_ITEMS = 50;

		private LogicArrayList<LogicVillageBackgroundData> m_backgrounds;
		private int m_homeType;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			if (stream.ReadBoolean())
			{
				m_backgrounds = new LogicArrayList<LogicVillageBackgroundData>();

				for (int i = 0, size = LogicMath.Min(stream.ReadVInt(), LogicSelectRandomBackgroundsCommand.MAX_ITEMS); i < size; i++)
				{
					m_backgrounds.Add(ByteStreamHelper.ReadDataReference(stream, LogicDataType.VILLAGE_BACKGROUND) as LogicVillageBackgroundData);
				}
			}

			m_homeType = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteBoolean(m_backgrounds != null);

			if (m_backgrounds != null)
			{
				encoder.WriteVInt(m_backgrounds.Size());

				for (int i = 0; i < m_backgrounds.Size(); i++)
				{
					ByteStreamHelper.WriteDataReference(encoder, m_backgrounds[i]);
				}
			}

			encoder.WriteVInt(m_homeType);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.SELECT_RANDOM_BACKGROUNDS;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicSelectRandomBackgroundsCommand::execute (0x1008D572C)
			LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

			if (playerAvatar == null)
			{
				return -1;
			}

			if (!level.GetSelectedBackgroundRandomMode(m_homeType))
			{
				return -4;
			}

			level.RemoveSelectedRandomBackgroundForHomeType(m_homeType);

			for (int i = 0; m_backgrounds != null && i < m_backgrounds.Size(); i++)
			{
				if (m_backgrounds[i] != null && m_backgrounds[i].GetHomeType() == m_homeType)
				{
					level.AddSelectedRandomBackground(m_backgrounds[i]);
				}
			}

			level.RefreshVillagesRandomBackgrounds(playerAvatar);
			return 0;
		}
	}
}