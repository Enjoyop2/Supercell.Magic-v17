using System;

namespace Supercell.Magic.Titan.EXception
{
	public class LogicException : Exception
	{
		public LogicException()
		{
		}

		public LogicException(string message) : base(message)
		{
		}
	}
}