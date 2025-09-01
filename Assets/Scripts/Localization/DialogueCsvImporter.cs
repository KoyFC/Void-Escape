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

        string[] lines = File.ReadAllLines(csvPath);
        if (lines.Length < 2)
        {
            Debug.LogError("CSV does not contain enough data.");
            return;
        }

        // Header row: first cell is ID, the rest are language codes
        string[] headers = ParseCsvLine(lines[0]);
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

        for (int i = 1; i < lines.Length; i++)
        {
            string[] cols = ParseCsvLine(lines[i]);
            if (cols.Length < 2) continue;

            string id = cols[0].Trim();

            for (int j = 1; j < cols.Length; j++)
            {
                string lang = headers[j].Trim();
                string text = cols[j].Trim().Trim('"'); // remove quotes if present
                if (!string.IsNullOrEmpty(id) && !string.IsNullOrEmpty(lang))
                    langDicts[lang][id] = text;
            }
        }

        // Output directory
        string outputDir = Path.Combine(Application.streamingAssetsPath, "Dialogues");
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

            string outPath = Path.Combine(outputDir, $"{langCode}.json");
            File.WriteAllText(outPath, json);
            Debug.Log($"Generated {outPath} with {wrapper.Entries.Count} entries.");
        }

        AssetDatabase.Refresh();
    }

    // Helper to split a CSV line
    private static string[] ParseCsvLine(string line)
    {
        return CsvSplitRegex.Split(line);
    }
}
#endif
