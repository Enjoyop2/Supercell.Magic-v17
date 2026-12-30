using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public class LogicSetPersonalWarPreferenceCommand : LogicCommand
	{
		private int m_warPreference;

		public LogicSetPersonalWarPreferenceCommand()
		{
			// LogicSetPersonalWarPreferenceCommand.
		}

		public LogicSetPersonalWarPreferenceCommand(int preference)
		{
			m_warPreference = preference;
		}

		public override void Destruct()
		{
			base.Destruct();
		}

		public override void Decode(ByteStream stream)
		{
			m_warPreference = stream.ReadInt();
			base.Decode(stream);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteInt(m_warPreference);
			base.Encode(encoder);
		}

		public override int Execute(LogicLevel level)
		{
			level.GetPlayerAvatar().GetChangeListener().WarPreferenceChanged(m_warPreference);
			return 0;
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.SET_PERSONAL_WAR_PREFERENCE;
		}
	}
}