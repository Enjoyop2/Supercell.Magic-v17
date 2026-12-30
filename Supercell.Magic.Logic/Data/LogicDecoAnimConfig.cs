using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Data
{
	/// <summary>v17.360.13 LogicDecoAnimConfig: the looks of a decoration.</summary>
	public class LogicDecoAnimConfig
	{
		private readonly LogicArrayList<string> m_idleAnimStart;

		public LogicDecoAnimConfig(LogicDecoData data)
		{
			int size = LogicMath.Min(LogicMath.Min(data.GetArraySize("IdleAnimStart"), data.GetArraySize("IdleAnimEnd")), data.GetArraySize("IdleAnimType"));

			m_idleAnimStart = new LogicArrayList<string>(size);

			for (int i = 0; i < size; i++)
			{
				m_idleAnimStart.Add(data.GetValue("IdleAnimStart", i));
			}
		}

		public LogicArrayList<string> GetIdleAnimStart()
		{
			return m_idleAnimStart;
		}
	}
}