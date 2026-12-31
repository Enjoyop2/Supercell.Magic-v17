namespace Supercell.Magic.Titan.Json
{
    using System;
    using System.Globalization;
    using System.Text;
    using Supercell.Magic.Titan.Debug;

    public class LogicJSONParser
    {
        // Limit recursion for client input.
        private const int MAX_DEPTH = 256;

        public static string CreateJSONString(LogicJSONNode root, int ensureCapacity = 20)
        {
            StringBuilder builder = new StringBuilder(ensureCapacity);
            root.WriteToString(builder);
            return builder.ToString();
        }

        public static void WriteString(string value, StringBuilder builder)
        {
            builder.Append('"');

            if (!string.IsNullOrEmpty(value))
            {
                for (int i = 0; i < value.Length; i++)
                {
                    char charValue = value[i];

                    switch (charValue)
                    {
                        case '\b':
                            builder.Append("\\b");
                            break;
                        case '\t':
                            builder.Append("\\t");
                            break;
                        case '\n':
                            builder.Append("\\n");
                            break;
                        case '\f':
                            builder.Append("\\f");
                            break;
                        case '\r':
                            builder.Append("\\r");
                            break;
                        case '"':
                            builder.Append("\\\"");
                            break;
                        case '\\':
                            builder.Append("\\\\");
                            break;
                        default:
                            if (charValue < ' ')
                            {
                                builder.Append("\\u").Append(((int) charValue).ToString("x4", CultureInfo.InvariantCulture));
                            }
                            else
                            {
                                builder.Append(charValue);
                            }

                            break;
                    }
                }
            }

            builder.Append('"');
        }

        public static void ParseError(string error)
        {
            Debugger.Warning("JSON Parse error: " + error);
        }

        public static LogicJSONNode Parse(string json)
        {
            return LogicJSONParser.ParseValue(new CharStream(json));
        }

        private static LogicJSONNode ParseValue(CharStream stream)
        {
            if (++stream.Depth > LogicJSONParser.MAX_DEPTH)
            {
                Debugger.Error("JSON Parse error: nested too deep");
            }

            stream.SkipWhitespace();

            char charValue = stream.NextChar();
            LogicJSONNode node = null;

            switch (charValue)
            {
                case '{':
                    node = LogicJSONParser.ParseObject(stream);
                    break;
                case '[':
                    node = LogicJSONParser.ParseArray(stream);
                    break;
                case 'n':
                    node = LogicJSONParser.ParseNull(stream);
                    break;
                case 'f':
                    node = LogicJSONParser.ParseBoolean(stream);
                    break;
                case 't':
                    node = LogicJSONParser.ParseBoolean(stream);
                    break;
                case '"':
                    node = LogicJSONParser.ParseString(stream);
                    break;
                case '-':
                    node = LogicJSONParser.ParseNumber(stream);
                    break;
                default:
                    if (charValue >= '0' && charValue <= '9')
                    {
                        node = LogicJSONParser.ParseNumber(stream);
                    }
                    else
                    {
                        LogicJSONParser.ParseError("Not of any recognized value: " + charValue);
                    }

                    break;
            }

            stream.Depth -= 1;
            return node;
        }

        public static LogicJSONArray ParseArray(string json)
        {
            return LogicJSONParser.ParseArray(new CharStream(json));
        }

        private static LogicJSONArray ParseArray(CharStream stream)
        {
            stream.SkipWhitespace();

            if (stream.Read() != '[')
            {
                LogicJSONParser.ParseError("Not an array");
                return null;
            }

            LogicJSONArray jsonArray = new LogicJSONArray();

            stream.SkipWhitespace();

            char nextChar = stream.NextChar();

            if (nextChar != '\0')
            {
                if (nextChar == ']')
                {
                    stream.Read();
                    return jsonArray;
                }

                while (true)
                {
                    LogicJSONNode node = LogicJSONParser.ParseValue(stream);

                    if (node != null)
                    {
                        jsonArray.Add(node);
                        stream.SkipWhitespace();

                        nextChar = stream.Read();

                        if (nextChar != ',')
                        {
                            if (nextChar == ']')
                            {
                                return jsonArray;
                            }

                            break;
                        }
                    }
                    else
                    {
                        break;
                    }
                }
            }

            LogicJSONParser.ParseError("Not an array");
            return null;
        }

        public static LogicJSONObject ParseObject(string json)
        {
            return LogicJSONParser.ParseObject(new CharStream(json));
        }

        private static LogicJSONObject ParseObject(CharStream stream)
        {
            stream.SkipWhitespace();

            if (stream.Read() != '{')
            {
                LogicJSONParser.ParseError("Not an object");
                return null;
            }

            LogicJSONObject jsonObject = new LogicJSONObject();

            stream.SkipWhitespace();

            char nextChar = stream.NextChar();

            if (nextChar != '\0')
            {
                if (nextChar == '}')
                {
                    stream.Read();
                    return jsonObject;
                }

                while (true)
                {
                    LogicJSONString key = LogicJSONParser.ParseString(stream);

                    if (key != null)
                    {
                        stream.SkipWhitespace();

                        nextChar = stream.Read();

                        if (nextChar != ':')
                        {
                            break;
                        }

                        LogicJSONNode node = LogicJSONParser.ParseValue(stream);

                        if (node != null)
                        {
                            jsonObject.Put(key.GetStringValue(), node);
                            stream.SkipWhitespace();

                            nextChar = stream.Read();

                            if (nextChar != ',')
                            {
                                if (nextChar == '}')
                                {
                                    return jsonObject;
                                }

                                break;
                            }
                        }
                        else
                        {
                            break;
                        }
                    }
                    else
                    {
                        break;
                    }
                }
            }

            LogicJSONParser.ParseError("Not an object");
            return null;
        }

        private static LogicJSONString ParseString(CharStream stream)
        {
            stream.SkipWhitespace();

            if (stream.Read() != '"')
            {
                LogicJSONParser.ParseError("Not a string");
                return null;
            }

            StringBuilder builder = new StringBuilder();

            while (true)
            {
                char nextChar = stream.Read();

                if (nextChar != '\0')
                {
                    if (nextChar != '"')
                    {
                        if (nextChar == '\\')
                        {
                            nextChar = stream.Read();

                            switch (nextChar)
                            {
                                case 'n':
                                {
                                    nextChar = '\n';
                                    break;
                                }

                                case 'r':
                                {
                                    nextChar = '\r';
                                    break;
                                }

                                case 't':
                                {
                                    nextChar = '\t';
                                    break;
                                }

                                case 'u':
                                {
                                    nextChar = (char) int.Parse(stream.Read(4), NumberStyles.HexNumber);
                                    break;
                                }

                                case 'b':
                                {
                                    nextChar = '\b';
                                    break;
                                }

                                case 'f':
                                {
                                    nextChar = '\f';
                                    break;
                                }

                                case '\0':
                                {
                                    LogicJSONParser.ParseError("Not a string");
                                    return null;
                                }
                            }
                        }

                        if (nextChar != '\0')
                        {
                            builder.Append(nextChar);
                        }
                    }
                    else
                    {
                        break;
                    }
                }
                else
                {
                    LogicJSONParser.ParseError("Not a string");
                    return null;
                }
            }

            return new LogicJSONString(builder.ToString());
        }

        private static LogicJSONBoolean ParseBoolean(CharStream stream)
        {
            stream.SkipWhitespace();

            char nextChar = stream.Read();

            if (nextChar == 'f')
            {
                if (stream.Read() == 'a' && stream.Read() == 'l' && stream.Read() == 's' && stream.Read() == 'e')
                {
                    return new LogicJSONBoolean(false);
                }
            }
            else if (nextChar == 't')
            {
                if (stream.Read() == 'r' && stream.Read() == 'u' && stream.Read() == 'e')
                {
                    return new LogicJSONBoolean(true);
                }
            }

            LogicJSONParser.ParseError("Not a boolean");
            return null;
        }

        private static LogicJSONNull ParseNull(CharStream stream)
        {
            stream.SkipWhitespace();

            char nextChar = stream.Read();

            if (nextChar == 'n')
            {
                if (stream.Read() == 'u' && stream.Read() == 'l' && stream.Read() == 'l')
                {
                    return new LogicJSONNull();
                }
            }

            LogicJSONParser.ParseError("Not a null");
            return null;
        }

        private static LogicJSONNumber ParseNumber(CharStream stream)
        {
            stream.SkipWhitespace();

            int start = stream.GetOffset();
            bool negative = stream.NextChar() == '-';
            if (negative)
                stream.Read();

            if (char.IsAsciiDigit(stream.NextChar()))
            {
                long value = 0;
                while (char.IsAsciiDigit(stream.NextChar()))
                    value = 10 * value + (stream.Read() - '0');

                if (stream.NextChar() is not ('.' or 'e' or 'E'))
                    return new LogicJSONNumber(negative ? -value : value);

                // Parse as double before rounding to float.
                if (stream.NextChar() == '.')
                {
                    stream.Read();
                    if (!char.IsAsciiDigit(stream.NextChar()))
                    {
                        LogicJSONParser.ParseError("Missing fractional digits");
                        return null;
                    }
                    while (char.IsAsciiDigit(stream.NextChar()))
                        stream.Read();
                }

                if (stream.NextChar() is 'e' or 'E')
                {
                    stream.Read();
                    if (stream.NextChar() is '+' or '-')
                        stream.Read();
                    while (char.IsAsciiDigit(stream.NextChar()))
                        stream.Read();
                }

                if (double.TryParse(stream.GetSpan(start), NumberStyles.Float, CultureInfo.InvariantCulture, out double number) &&
                    float.IsFinite((float) number))
                    return new LogicJSONNumber((float) number);
            }

            LogicJSONParser.ParseError("Not a number");
            return null;
        }

        private class CharStream
        {
            private readonly string m_string;
            private int m_offset;

            public int Depth;

            public CharStream(string str)
            {
                this.m_string = str;
            }

            public int GetOffset() => this.m_offset;
            public ReadOnlySpan<char> GetSpan(int start) => this.m_string.AsSpan(start, this.m_offset - start);

            public char Read()
            {
                if (this.m_offset >= this.m_string.Length)
                {
                    return '\0';
                }

                return this.m_string[this.m_offset++];
            }

            public string Read(int length)
            {
                if (this.m_offset + length >= this.m_string.Length)
                {
                    return null;
                }

                string str = this.m_string.Substring(this.m_offset, length);
                this.m_offset += length;
                return str;
            }

            public char NextChar()
            {
                if (this.m_offset >= this.m_string.Length)
                {
                    return '\0';
                }

                return this.m_string[this.m_offset];
            }

            public void SkipWhitespace()
            {
                while (this.m_offset < this.m_string.Length && this.m_string[this.m_offset] <= ' ' && this.m_string[this.m_offset] != '\0')
                {
                    this.m_offset++;
                }
            }
        }
    }
}