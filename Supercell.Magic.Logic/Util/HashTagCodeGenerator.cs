using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Util
{
	public class HashTagCodeGenerator
	{
		public static readonly HashTagCodeGenerator m_instance = new HashTagCodeGenerator();

		public const string CONVERSION_TAG = "#";
		public const string CONVERSION_CHARS = "0289PYLQGRJCUV";

		private readonly LogicLongToCodeConverterUtil m_codeConverterUtil;

		private HashTagCodeGenerator()
		{
			m_codeConverterUtil = new LogicLongToCodeConverterUtil(HashTagCodeGenerator.CONVERSION_TAG, HashTagCodeGenerator.CONVERSION_CHARS);
		}

		public string ToCode(LogicLong logicLong)
		{
			return m_codeConverterUtil.ToCode(logicLong);
		}

		public LogicLong ToId(string value)
		{
			if (value.Length == 0)
			{
				return null;
			}

			LogicLong id = m_codeConverterUtil.ToId(value.ToUpperInvariant().Replace("O", "0"));

			if (id.GetHigherInt() == -1 || id.GetLowerInt() == -1)
			{
				return null;
			}

			return id;
		}
	}
}