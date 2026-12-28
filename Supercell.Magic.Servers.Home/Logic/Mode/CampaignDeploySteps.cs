namespace Supercell.Magic.Servers.Home.Logic.Mode
{
    using System;
    using System.Text;
    using Supercell.Magic.Titan.CSV;
    using Supercell.Magic.Titan.Exception;
    using Supercell.Magic.Titan.Json;

    internal static class CampaignDeploySteps
    {
        internal static bool IsValid(LogicJSONObject entry)
        {
            var levels = entry.GetJSONArray("levels");
            for (int i = 0; levels != null && i < levels.Size(); i++)
            {
                var file = levels.GetJSONObject(i)?.GetJSONObject("deploySteps");
                string csv = file?.GetJSONString("Content")?.GetStringValue();
                if (string.IsNullOrEmpty(csv))
                    continue;

                try
                {
                    // Match the campaign parser's row boundaries. LogicDeployStepData.Decode reads at most 32 UTF-8 bytes per TID.
                    var rows = new CSVNode(csv.Replace("\r\n", "\n").Split('\n'), "deploySteps").GetTable();
                    for (int j = 0; j < rows.GetRowCount(); j++)
                    {
                        if (Encoding.UTF8.GetByteCount(rows.GetRowAt(j).GetValue("TID", 0)) > 32)
                            return false;
                    }
                }
                catch (Exception error) when (error is FormatException or OverflowException or LogicException or IndexOutOfRangeException or NullReferenceException)
                {
                    // Titan CSV rejects malformed numbers, unknown column types and mismatched column counts.
                    return false;
                }
            }

            return true;
        }
    }
}
