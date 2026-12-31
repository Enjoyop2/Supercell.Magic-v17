namespace Supercell.Magic.Titan.Json
{
    using System.Globalization;
    using System.Text;

    public class LogicJSONNumber : LogicJSONNode
    {
        private long m_value;
        private float m_floatValue;
        private bool m_isFloat;

        public LogicJSONNumber()
        {
            this.m_value = 0;
        }

        public LogicJSONNumber(int value)
        {
            this.m_value = value;
        }

        public LogicJSONNumber(long value)
        {
            this.m_value = value;
        }

        internal LogicJSONNumber(float value)
        {
            this.m_floatValue = value;
            this.m_isFloat = true;
        }

        public int GetIntValue()
        {
            return this.m_isFloat ? (int) this.m_floatValue : (int) this.m_value;
        }

        public long GetLongValue()
        {
            return this.m_isFloat ? (long) this.m_floatValue : this.m_value;
        }

        public void SetIntValue(int value)
        {
            this.m_isFloat = false;
            this.m_value = value;
        }

        public override LogicJSONNodeType GetJSONNodeType()
        {
            return LogicJSONNodeType.NUMBER;
        }

        public override void WriteToString(StringBuilder builder)
        {
            if (!this.m_isFloat)
            {
                builder.Append(this.m_value);
                return;
            }

            // Exponent relative to the integer significand.
            if (this.m_floatValue == 0)
            {
                builder.Append('0');
                return;
            }
            if (this.m_floatValue < 0)
                builder.Append('-');
            string digits = float.Abs(this.m_floatValue).ToString("R", CultureInfo.InvariantCulture);
            int exponent = 0;
            int marker = digits.IndexOf('E');
            if (marker >= 0)
            {
                exponent = int.Parse(digits[(marker + 1)..], CultureInfo.InvariantCulture);
                digits = digits[..marker];
            }
            int point = digits.IndexOf('.');
            if (point >= 0)
            {
                exponent -= digits.Length - point - 1;
                digits = digits.Remove(point, 1).TrimStart('0');
            }
            string significand = digits.TrimEnd('0');
            exponent += digits.Length - significand.Length;

            if (exponent is < -10 or > 10)
                builder.Append(significand).Append('e').Append(exponent.ToString(CultureInfo.InvariantCulture));
            else if (exponent >= 0)
                builder.Append(significand).Append('0', exponent);
            else if (significand.Length + exponent <= 0)
                builder.Append("0.").Append('0', -exponent - significand.Length).Append(significand);
            else
                builder.Append(significand.Insert(significand.Length + exponent, "."));
        }
    }
}