namespace Supercell.Magic.Titan.CSV
{
    using System;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Util;

    public class CSVNode
    {
        private readonly string m_fileName;
        private CSVTable m_table;

        public CSVNode(string[] lines, string fileName)
        {
            this.m_fileName = fileName;
            this.Load(lines);
        }

        public void Load(string[] lines)
        {
            this.m_table = new CSVTable(this, lines.Length);

            if (lines.Length >= 2)
            {
                int headerLine = 0;
                int colOffset = 0;

                LogicArrayList<string> columnNames = this.ParseLine(lines[0]);
                LogicArrayList<string> columnTypes = this.ParseLine(lines[1]);

                // Handle hierarchical CSVs (e.g. logic/upgrade_tasks.csv) where line 0 is a section title
                // and line 1/2 have an empty first column followed by column names / types.
                if (lines.Length >= 3 &&
                    columnNames.Size() >= 2 &&
                    !string.IsNullOrEmpty(columnNames[0]) &&
                    string.IsNullOrEmpty(columnNames[1]) &&
                    columnTypes.Size() >= 2 &&
                    string.IsNullOrEmpty(columnTypes[0]) &&
                    string.Equals(columnTypes[1], "Name", StringComparison.OrdinalIgnoreCase))
                {
                    headerLine = 1;
                    colOffset = 1;
                    columnNames = columnTypes;
                    columnTypes = this.ParseLine(lines[2]);
                }

                for (int i = colOffset; i < columnNames.Size(); i++)
                {
                    this.m_table.AddColumn(columnNames[i]);
                }

                for (int i = colOffset; i < columnTypes.Size(); i++)
                {
                    string type = columnTypes[i];
                    int columnType = -1;

                    if (!string.IsNullOrEmpty(type))
                    {
                        if (string.Equals(type, "string", StringComparison.OrdinalIgnoreCase))
                        {
                            columnType = 0;
                        }
                        else if (string.Equals(type, "int", StringComparison.OrdinalIgnoreCase))
                        {
                            columnType = 1;
                        }
                        else if (string.Equals(type, "boolean", StringComparison.OrdinalIgnoreCase) ||
                                 string.Equals(type, "bool", StringComparison.OrdinalIgnoreCase))
                        {
                            columnType = 2;
                        }
                        else if (string.Equals(type, "float", StringComparison.OrdinalIgnoreCase))
                        {
                            columnType = 0;
                        }
                        else
                        {
                            Debugger.Error(string.Format("Invalid column type '{0}', column name {1}, file {2}. Expecting: int/string/boolean.", columnTypes[i], columnNames[i], this.m_fileName));
                        }
                    }

                    this.m_table.AddColumnType(columnType);
                }

                this.m_table.ValidateColumnTypes();

                int dataStart = headerLine + 2;
                if (lines.Length > dataStart)
                {
                    for (int i = dataStart; i < lines.Length; i++)
                    {
                        LogicArrayList<string> values = this.ParseLine(lines[i]);

                        if (values.Size() > colOffset)
                        {
                            if (!string.IsNullOrEmpty(values[colOffset]))
                            {
                                this.m_table.CreateRow();
                            }

                            for (int j = colOffset; j < values.Size(); j++)
                            {
                                this.m_table.AddAndConvertValue(values[j], j - colOffset);
                            }
                        }
                    }
                }
            }
        }

        public LogicArrayList<string> ParseLine(string line)
        {
            bool inQuote = false;
            string readField = string.Empty;

            LogicArrayList<string> fields = new LogicArrayList<string>();

            for (int i = 0; i < line.Length; i++)
            {
                char currentChar = line[i];

                if (currentChar == '"')
                {
                    if (inQuote)
                    {
                        if (i + 1 < line.Length && line[i + 1] == '"')
                        {
                            readField += currentChar;
                        }
                        else
                        {
                            inQuote = false;
                        }
                    }
                    else
                    {
                        inQuote = true;
                    }
                }
                else if (currentChar == ',' && !inQuote)
                {
                    fields.Add(readField);
                    readField = string.Empty;
                }
                else
                {
                    readField += currentChar;
                }
            }

            fields.Add(readField);

            return fields;
        }

        public string GetFileName()
        {
            return this.m_fileName;
        }

        public CSVTable GetTable()
        {
            return this.m_table;
        }
    }
}