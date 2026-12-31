namespace Supercell.Magic.Titan.CSV
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Util;

    public class CSVNode
    {
        private readonly string m_fileName;
        private CSVTable m_table;

        internal CSVNode(string fileName, int count)
        {
            this.m_fileName = fileName;
            this.m_table = new CSVTable(this, count);
        }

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

                if (lines.Length >= 3 &&
                    columnNames.Size() >= 2 &&
                    !string.IsNullOrEmpty(columnNames[0]) &&
                    string.IsNullOrEmpty(columnNames[1]) &&
                    columnTypes.Size() >= 2 &&
                    string.IsNullOrEmpty(columnTypes[0]) &&
                    string.Equals(columnTypes[1], "Name", StringComparison.OrdinalIgnoreCase))
                {
                    // Animations and cameras use one item per section.
                    if (this.m_fileName == "csv/animations.csv" || this.m_fileName == "csv/skin_cameras.csv")
                    {
                        this.LoadSections(lines);
                        return;
                    }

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

        private void LoadSections(string[] lines)
        {
            // Column order can change between sections.
            var columns = new Dictionary<string, int>();
            var sections = new List<int>();
            this.m_table.AddColumn("Section");
            this.m_table.AddColumnType(0);
            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Length == 0 || string.IsNullOrEmpty(this.ParseLine(lines[i])[0]))
                    continue;

                sections.Add(i);
                var names = this.ParseLine(lines[++i]);
                var types = this.ParseLine(lines[++i]);
                for (int j = 1; j < names.Size(); j++)
                {
                    if (names[j].Length == 0 || columns.ContainsKey(names[j]))
                        continue;
                    columns.Add(names[j], columns.Count + 1);
                    this.m_table.AddColumn(names[j]);
                    this.m_table.AddColumnType(types[j].ToLowerInvariant() switch
                    {
                        "int" => 1, "boolean" or "bool" => 2, "string" or "float" => 0,
                        _ => throw new InvalidDataException($"Invalid type {types[j]} for {names[j]} in {this.m_fileName}")
                    });
                }
            }

            sections.Add(lines.Length);
            for (int i = 0; i < sections.Count - 1; i++)
            {
                int start = sections[i];
                int end = sections[i + 1];
                int first = start + 3;
                while (first < end && lines[first].Length == 0)
                    first++;
                if (first >= end)
                    continue; // The client drops a section without rows.

                var names = this.ParseLine(lines[start + 1]);
                string[] values = new string[columns.Count + 1];
                values[0] = this.ParseLine(lines[start])[0];
                this.m_table.CreateRow();
                for (int line = start + 3; line < end; line++)
                {
                    if (lines[line].Length > 0)
                    {
                        var fields = this.ParseLine(lines[line]);
                        for (int j = 1; j < fields.Size(); j++)
                        {
                            if (names[j].Length > 0)
                                values[columns[names[j]]] = fields[j];
                        }
                    }
                    for (int j = 0; j < values.Length; j++)
                        this.m_table.AddAndConvertValue(values[j], j);
                    Array.Clear(values);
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
                            i++;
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