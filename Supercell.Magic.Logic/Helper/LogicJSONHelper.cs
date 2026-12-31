namespace Supercell.Magic.Logic.Helper
{
    using System.Collections.Generic;
    using System.Linq;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Offer;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public static class LogicJSONHelper
    {
        public static bool GetBool(LogicJSONObject jsonObject, string key)
        {
            LogicJSONBoolean jsonBoolean = jsonObject.GetJSONBoolean(key);

            if (jsonBoolean != null)
            {
                return jsonBoolean.IsTrue();
            }

            return false;
        }

        public static bool GetBool(LogicJSONObject jsonObject, string key, bool defaultValue)
        {
            return jsonObject.GetJSONBoolean(key)?.IsTrue() ?? defaultValue;
        }

        public static LogicLong GetLogicLong(LogicJSONObject jsonObject, string key)
        {
            return new LogicLong(LogicJSONHelper.GetInt(jsonObject, key + "_hi"), LogicJSONHelper.GetInt(jsonObject, key + "_lo"));
        }

        public static void SetInt(LogicJSONObject jsonObject, string key, int value)
        {
            jsonObject.Put(key, new LogicJSONNumber(value));
        }

        public static void SetString(LogicJSONObject jsonObject, string key, string value)
        {
            jsonObject.Put(key, new LogicJSONString(value));
        }

        public static void SetBool(LogicJSONObject jsonObject, string key, bool value)
        {
            jsonObject.Put(key, new LogicJSONBoolean(value));
        }

        public static void SetLogicLong(LogicJSONObject jsonObject, string key, LogicLong value)
        {
            if (value != null)
            {
                LogicJSONHelper.SetInt(jsonObject, key + "_hi", value.GetHigherInt());
                LogicJSONHelper.SetInt(jsonObject, key + "_lo", value.GetLowerInt());
            }
        }

        public static int GetInt(LogicJSONObject jsonObject, string key)
        {
            return LogicJSONHelper.GetInt(jsonObject, key, -1, true);
        }

        public static int GetInt(LogicJSONObject jsonObject, string key, int defaultValue)
        {
            return LogicJSONHelper.GetInt(jsonObject, key, defaultValue, false);
        }

        public static int GetInt(LogicJSONObject jsonObject, string key, int defaultValue, bool throwIfNotExist)
        {
            if (jsonObject != null)
            {
                if (key.Length != 0)
                {
                    if (jsonObject.Get(key) is LogicJSONString stringValue)
                    {
                        return LogicStringUtil.ConvertToInt(stringValue.GetStringValue());
                    }

                    LogicJSONNumber number = jsonObject.GetJSONNumber(key);

                    if (number != null)
                    {
                        return number.GetIntValue();
                    }

                    if (!throwIfNotExist)
                    {
                        return defaultValue;
                    }

                    Debugger.Error(string.Format("Json number with key='{0}' not found!", key));
                }
            }

            return -1;
        }

        public static long GetLong(LogicJSONObject jsonObject, string key, long defaultValue)
        {
            if (jsonObject.Get(key) is LogicJSONString stringValue)
            {
                return LogicStringUtil.ConvertToLong(stringValue.GetStringValue());
            }

            LogicJSONNumber number = jsonObject.GetJSONNumber(key);
            return number != null ? number.GetLongValue() : defaultValue;
        }

        public static void SetLong(LogicJSONObject jsonObject, string key, long value)
        {
            jsonObject.Put(key, new LogicJSONNumber(value));
        }

        public static LogicData GetDataFromObject(LogicJSONObject jsonObject, string key, LogicDataType dataType, LogicData defaultValue)
        {
            LogicData data = LogicDataTables.GetDataById(LogicJSONHelper.GetInt(jsonObject, key, 0)) ?? defaultValue;

            if (data != null && data.GetDataType() != dataType)
            {
                Debugger.Warning(string.Format("Incorrect data type ({0}), {1} expected: {2}", data.GetDataType(), dataType, key));
                return null;
            }

            return data;
        }

        public static void PutDataToObjectAsInt(LogicJSONObject jsonObject, string key, LogicData data)
        {
            jsonObject.Put(key, new LogicJSONNumber(data != null ? data.GetGlobalID() : 0));
        }

        public static void CopyIntArray(LogicJSONArray jsonArray, LogicArrayList<int> values, int defaultValue = -1)
        {
            values.Clear();

            // The lists with the default 0 take only real numbers.
            for (int i = 0; jsonArray != null && i < jsonArray.Size(); i++)
            {
                values.Add(defaultValue == 0 ? jsonArray.GetJSONNumber(i)?.GetIntValue() ?? 0 : LogicJSONHelper.GetInt(jsonArray, i, defaultValue));
            }
        }

        private static int GetInt(LogicJSONArray jsonArray, int index, int defaultValue)
        {
            return jsonArray.Get(index) switch
            {
                LogicJSONNumber number => number.GetIntValue(),
                LogicJSONString text => LogicStringUtil.ConvertToInt(text.GetStringValue()),
                _ => defaultValue
            };
        }

        public static void CopyBoolArray(LogicJSONArray jsonArray, LogicArrayList<bool> values)
        {
            values.Clear();

            for (int i = 0; jsonArray != null && i < jsonArray.Size(); i++)
            {
                values.Add((jsonArray.Get(i) as LogicJSONBoolean)?.IsTrue() ?? false);
            }
        }

        public static void CopyMapFromJSON(LogicJSONArray jsonArray, Dictionary<int, int> map)
        {
            for (int i = 0; jsonArray != null && i + 1 < jsonArray.Size(); i += 2)
            {
                map[LogicJSONHelper.GetInt(jsonArray, i, -1)] = LogicJSONHelper.GetInt(jsonArray, i + 1, -1);
            }
        }

        public static LogicJSONArray CreateJSONFromMap(Dictionary<int, int> map)
        {
            LogicJSONArray jsonArray = new LogicJSONArray(2 * map.Count);

            foreach (KeyValuePair<int, int> entry in map.OrderBy(entry => entry.Key))
            {
                jsonArray.Add(new LogicJSONNumber(entry.Key));
                jsonArray.Add(new LogicJSONNumber(entry.Value));
            }

            return jsonArray;
        }

        public static LogicJSONArray CreateJSONArray(LogicArrayList<int> values)
        {
            LogicJSONArray jsonArray = new LogicJSONArray(values.Size());

            for (int i = 0; i < values.Size(); i++)
            {
                jsonArray.Add(new LogicJSONNumber(values[i]));
            }

            return jsonArray;
        }

        public static LogicJSONArray CreateJSONArray(LogicArrayList<bool> values)
        {
            LogicJSONArray jsonArray = new LogicJSONArray(values.Size());

            for (int i = 0; i < values.Size(); i++)
            {
                jsonArray.Add(new LogicJSONBoolean(values[i]));
            }

            return jsonArray;
        }

        public static LogicJSONArray CreateJSONArray(LogicArrayList<LogicData> values)
        {
            LogicJSONArray jsonArray = new LogicJSONArray(values.Size());

            for (int i = 0; i < values.Size(); i++)
            {
                jsonArray.Add(values[i] != null ? (LogicJSONNode) new LogicJSONNumber(values[i].GetGlobalID()) : new LogicJSONNull());
            }

            return jsonArray;
        }

        // Invalid IDs still occupy a slot.
        public static void CopyDataArray(LogicJSONArray jsonArray, LogicArrayList<LogicData> values, LogicDataType dataType)
        {
            values.Clear();

            for (int i = 0; jsonArray != null && i < jsonArray.Size(); i++)
            {
                values.Add(LogicDataTables.GetDataById((jsonArray.Get(i) as LogicJSONNumber)?.GetIntValue() ?? 0, dataType));
            }
        }

        public static string GetString(LogicJSONObject jsonObject, string key)
        {
            return LogicJSONHelper.GetString(jsonObject, key, string.Empty, true);
        }

        public static string GetString(LogicJSONObject jsonObject, string key, string defaultValue, bool throwIfNotExist)
        {
            if (jsonObject != null)
            {
                if (key.Length != 0)
                {
                    LogicJSONString stringValue = jsonObject.GetJSONString(key);

                    if (stringValue != null)
                    {
                        return stringValue.GetStringValue();
                    }

                    if (!throwIfNotExist)
                    {
                        return defaultValue;
                    }

                    Debugger.Error(string.Format("Json string with key='{0}' not found!", key));
                }
            }

            return null;
        }

        public static void AddDataToArray(LogicJSONArray jsonArray, LogicData data)
        {
            jsonArray.Add(new LogicJSONString(data != null ? data.GetGlobalID().ToString() : string.Empty));
        }

        public static LogicData GetDataFromArray(LogicJSONArray jsonArray, int index)
        {
            LogicData data = LogicDataTables.GetDataById(LogicStringUtil.ConvertToInt(jsonArray.GetJSONString(index)?.GetStringValue() ?? string.Empty));

            if (data == null)
            {
                Debugger.Warning("Unable to load data. index:" + index);
            }

            return data;
        }

        public static LogicData GetLogicData(LogicJSONObject jsonObject, string key)
        {
            LogicData data = LogicDataTables.GetDataById(LogicJSONHelper.GetInt(jsonObject, key, -1));

            if (data == null)
            {
                Debugger.Warning("Unable to load data. key: " + key);
            }

            return data;
        }

        public static LogicData GetLogicData(LogicJSONObject jsonObject, string key, LogicData defaultValue)
        {
            return LogicDataTables.GetDataById(LogicJSONHelper.GetInt(jsonObject, key, -1)) ?? defaultValue;
        }

        public static LogicDeliverable GetLogicDeliverable(LogicJSONObject jsonObject)
        {
            int type = LogicStringUtil.ConvertToInt(LogicJSONHelper.GetString(jsonObject, "type"));
            LogicDeliverable deliverable = LogicDeliverableFactory.CreateByType(type);
            if (deliverable == null)
                return null;

            string key = type switch
            {
                1 or 11 => "resource",
                2 => "building",
                3 => "decoration",
                7 => "scaledResource",
                8 => "magicItem",
                9 => "skin",
                10 => "premiumPass",
                12 => "villageBackground",
                13 => "buildingPart",
                14 => "eventPass",
                15 => "characterItem",
                17 => "villagerApprentice",
                18 => "eventPassMini",
                19 => "consumable",
                20 => "upgradableChest",
                21 => "specificChest",
                22 => "starterPass",
                23 => "craftingEventPass",
                24 => "buildingLevel",
                25 => "heroLevel",
                26 => "troopLevel",
                27 => "spellLevel",
                28 => "petLevel",
                29 => "emote",
                _ => null
            };
            deliverable.ReadFromJSON(key != null && jsonObject.Get(key) is LogicJSONObject payload ? payload : jsonObject);
            return deliverable;
        }

        public static void SetLogicData(LogicJSONObject jsonObject, string key, LogicData value)
        {
            jsonObject.Put(key, new LogicJSONString(value != null ? value.GetGlobalID().ToString() : string.Empty));
        }
    }
}