#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.IO;

public static class TextXlsxToJsonImporter
{
    #region Public Methods
    [MenuItem("Tools/Import Text XLSX -> JSONs")]
    public static void ImportXlsx()
    {
        string filePath = EditorUtility.OpenFilePanel("Select XLSX file", "", "xlsx");
        if (string.IsNullOrEmpty(filePath) || !BaseXlsxImporter.ValidateXlsxFile(filePath)) return;

        List<string[]> xlsxData = BaseXlsxImporter.ParseXlsxFile(filePath);
        if (xlsxData.Count < 2 || xlsxData[0].Length < 2)
        {
            Debug.LogError("XLSX must have at least ID column and one language column with data rows.");
            return;
        }

        string[] headers = xlsxData[0];
        var langDicts = new Dictionary<string, List<DialogueEntry>>();

        // Initialize language dictionaries
        for (int j = 1; j < headers.Length; j++)
        {
            string lang = headers[j].Trim();
            if (!string.IsNullOrEmpty(lang))
                langDicts[lang] = new List<DialogueEntry>();
        }

        // Process data rows
        for (int i = 1; i < xlsxData.Count; i++)
        {
            string[] cols = xlsxData[i];
            if (cols.Length < 2) continue;

            string id = cols[0].Trim();
            if (string.IsNullOrEmpty(id)) continue;

            for (int j = 1; j < cols.Length && j < headers.Length; j++)
            {
                string lang = headers[j].Trim();
                if (langDicts.ContainsKey(lang))
                    langDicts[lang].Add(new DialogueEntry { ID = id, Text = cols[j].Trim() });
            }
        }

        // Save JSON files
        BaseXlsxImporter.EnsureOutputDirectory();
        string outputDir = Path.Combine(Application.streamingAssetsPath, "Languages");

        foreach (var kvp in langDicts)
        {
            var wrapper = new DialogueDataWrapper { Entries = kvp.Value };
            string json = JsonUtility.ToJson(wrapper, true);
            string outPath = Path.Combine(outputDir, $"{kvp.Key}_Text.json");
            File.WriteAllText(outPath, json);
            Debug.Log($"Generated {outPath} with {wrapper.Entries.Count} entries.");
        }

        AssetDatabase.Refresh();
    }
    #endregion

    #region Data Classes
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
    #endregion
}
#endif
