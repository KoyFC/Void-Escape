#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;

public static class DialogueCsvToJsonImporter
{
    // Regex that splits on commas but ignores commas inside quotes
    private static readonly Regex CsvSplitRegex = new Regex(",(?=(?:[^\"]*\"[^\"]*\")*[^\"]*$)"); // wtf

    [MenuItem("Tools/Import Dialogue CSV -> JSONs")]
    public static void ImportCsv()
    {
        string csvPath = EditorUtility.OpenFilePanel("Select CSV file", "", "csv");
        if (string.IsNullOrEmpty(csvPath)) return;

        string csvContent = File.ReadAllText(csvPath);
        if (string.IsNullOrEmpty(csvContent))
        {
            Debug.LogError("CSV file is empty.");
            return;
        }

        List<string[]> csvData = ParseCsvContent(csvContent);
        if (csvData.Count < 2)
        {
            Debug.LogError("CSV does not contain enough data.");
            return;
        }

        // Header row: first cell is ID, the rest are language codes
        string[] headers = csvData[0];
        if (headers.Length < 2)
        {
            Debug.LogError("CSV must have at least ID and one language.");
            return;
        }

        // Create a dictionary per language
        var langDicts = new Dictionary<string, Dictionary<string, string>>();
        for (int j = 1; j < headers.Length; j++) // Column 1 is the first language
        {
            string lang = headers[j].Trim();
            langDicts[lang] = new Dictionary<string, string>();
        }

        for (int i = 1; i < csvData.Count; i++)
        {
            string[] cols = csvData[i];
            if (cols.Length < 2) continue;

            string id = cols[0].Trim();

            for (int j = 1; j < cols.Length; j++)
            {
                string lang = headers[j].Trim();
                string text = cols[j].Trim(); // Don't remove quotes here, they're already handled by ParseCsvContent
                if (!string.IsNullOrEmpty(id) && !string.IsNullOrEmpty(lang))
                    langDicts[lang][id] = text;
            }
        }

        // Output directory
        string outputDir = Path.Combine(Application.streamingAssetsPath, "Languages");
        if (!Directory.Exists(outputDir))
            Directory.CreateDirectory(outputDir);

        // Save one JSON per language
        foreach (var kvp in langDicts)
        {
            string langCode = kvp.Key;

            // Wrap dictionary into serializable list
            DialogueDataWrapper wrapper = new DialogueDataWrapper();
            foreach (var entry in kvp.Value)
                wrapper.Entries.Add(new DialogueEntry { ID = entry.Key, Text = entry.Value });

            string json = JsonUtility.ToJson(wrapper, true);

            string outPath = Path.Combine(outputDir, $"{langCode}_Text.json");
            File.WriteAllText(outPath, json);
            Debug.Log($"Generated {outPath} with {wrapper.Entries.Count} entries.");
        }

        AssetDatabase.Refresh();
    }

    private static List<string[]> ParseCsvContent(string csvContent)
    {
        List<string[]> result = new List<string[]>();
        List<string> currentRow = new List<string>();
        string currentField = "";
        bool inQuotes = false;
        
        for (int i = 0; i < csvContent.Length; i++)
        {
            char c = csvContent[i];
            
            if (c == '"')
            {
                if (inQuotes && i + 1 < csvContent.Length && csvContent[i + 1] == '"')
                {
                    // Escaped quote
                    currentField += '"';
                    i++; // Skip next quote
                }
                else
                {
                    inQuotes = !inQuotes;
                }
            }
            else if (c == ',' && !inQuotes)
            {
                currentRow.Add(currentField);
                currentField = "";
            }
            else if ((c == '\n' || c == '\r') && !inQuotes)
            {
                if (c == '\r' && i + 1 < csvContent.Length && csvContent[i + 1] == '\n')
                {
                    i++; // Skip \n in \r\n
                }
                
                if (currentRow.Count > 0 || !string.IsNullOrEmpty(currentField))
                {
                    currentRow.Add(currentField);
                    result.Add(currentRow.ToArray());
                    currentRow.Clear();
                    currentField = "";
                }
            }
            else
            {
                currentField += c;
            }
        }
        
        // Add last field and row if exists
        if (currentRow.Count > 0 || !string.IsNullOrEmpty(currentField))
        {
            currentRow.Add(currentField);
            result.Add(currentRow.ToArray());
        }
        
        return result;
    }

    [System.Serializable]
    private class DialogueDataWrapper
    {
        public List<DialogueEntry> Entries = new List<DialogueEntry>();
    }

    [System.Serializable]
    private class DialogueEntry
    {
        public string ID;
        public string Text;
    }
}
#endif
