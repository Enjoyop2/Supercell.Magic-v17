namespace Supercell.Magic.Titan.Util
{
    using System.Text;
    using System.Text.RegularExpressions;
    using Supercell.Magic.Titan.Debug;

    public static class LogicStringUtil
    {
        public static byte[] GetBytes(string str)
        {
            return Encoding.UTF8.GetBytes(str);
        }

        public static string CreateString(byte[] value, int offset, int length)
        {
            return Encoding.UTF8.GetString(value, offset, length);
        }

        public static bool IsInteger(string value)
        {
            return Regex.IsMatch(value, @"\A[-+]?[0-9]{1,10}\z");
        }

        public static long ConvertToLong(string value)
        {
            int startIndex = value.StartsWith('-') ? 1 : 0;

            if (value.Length == startIndex || value.Length > 20)
            {
                return 0;
            }

            for (int i = startIndex; i < value.Length; i++)
            {
                if (value[i] < '0' || value[i] > '9')
                {
                    return 0;
                }
            }

            if (long.TryParse(value, out long result))
            {
                return result;
            }

            return startIndex == 1 ? long.MinValue : long.MaxValue;
        }

        public static int ConvertToInt(string value)
        {
            return LogicStringUtil.ConvertToInt(value, 0, value.Length);
        }

        public static int ConvertToInt(string value, int startIndex, int endIndex)
        {
            int length = endIndex - startIndex;

            if (length <= 0)
            {
                Debugger.Warning("LogicStringUtil::convertToInt empty String");
            }
            else
            {
                if (length < 12)
                {
                    for (int i = length > 1 && (value[startIndex] == '-' || value[startIndex] == '+') ? 1 : 0; i < length; i++)
                    {
                        if (value[startIndex + i] < '0' || value[startIndex + i] > '9')
                        {
                            Debugger.Warning("LogicStringUtil::convertToInt invalid value: : " + value.Substring(startIndex, length));
                            return 0;
                        }
                    }

                    return unchecked((int) long.Parse(value.Substring(startIndex, length)));
                }

                Debugger.Warning("LogicStringUtil::convertToInt too long value: " + value.Substring(startIndex, length));
            }

            return 0;
        }
    }
}