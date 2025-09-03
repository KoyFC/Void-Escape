#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.IO;

public static class ItemXlsxImporter
{
    #region Public Methods
    [MenuItem("Tools/Import Shop Items XLSX -> JSONs")]
    public static void ImportXlsx()
    {
        string filePath = EditorUtility.OpenFilePanel("Select Shop Items XLSX", "", "xlsx");
        if (string.IsNullOrEmpty(filePath) || !BaseXlsxImporter.ValidateXlsxFile(filePath)) return;

        List<string[]> xlsxData = BaseXlsxImporter.ParseXlsxFile(filePath);
        if (xlsxData.Count < 2 || xlsxData[0].Length < 3)
        {
            Debug.LogError("XLSX must have at least ID and one localized Name/Description pair with data rows.");
            return;
        }

        string[] headers = xlsxData[0];
        var langDict = new Dictionary<string, List<ItemEntry>>();

        // Initialize language dictionaries (expecting <Lang>_Name, <Lang>_Desc)
        for (int j = 1; j < headers.Length; j += 2)
        {
            string langCode = headers[j].Split('_')[0].Trim();
            if (!string.IsNullOrEmpty(langCode) && !langDict.ContainsKey(langCode))
                langDict[langCode] = new List<ItemEntry>();
        }

        // Process data rows
        for (int i = 1; i < xlsxData.Count; i++)
        {
            string[] cols = xlsxData[i];
            if (cols.Length < 3) continue;

            string id = cols[0].Trim();
            if (string.IsNullOrEmpty(id)) continue;

            for (int j = 1; j < headers.Length; j += 2)
            {
                if (j + 1 >= headers.Length) break;
                
                string langCode = headers[j].Split('_')[0].Trim();
                if (!langDict.ContainsKey(langCode)) continue;

                string name = j < cols.Length ? cols[j].Trim() : "";
                string desc = (j + 1) < cols.Length ? cols[j + 1].Trim() : "";

                langDict[langCode].Add(new ItemEntry
                {
                    ID = id,
                    LanguageData = new ItemDataSO.ItemLanguageData { Name = name, Description = desc }
                });
            }
        }

        // Save JSON files
        BaseXlsxImporter.EnsureOutputDirectory();
        string outputDir = Path.Combine(Application.streamingAssetsPath, "Languages");

        foreach (var kvp in langDict)
        {
            var wrapper = new ItemDataWrapper { Items = kvp.Value };
            string json = JsonUtility.ToJson(wrapper, true);
            string outPath = Path.Combine(outputDir, $"{kvp.Key}_Items.json");
            File.WriteAllText(outPath, json);
            Debug.Log($"Generated {outPath} with {wrapper.Items.Count} items.");
        }

        AssetDatabase.Refresh();
    }
    #endregion

    #region Data Classes
    [System.Serializable]
    public class ItemDataWrapper
    {
        public List<ItemEntry> Items = new List<ItemEntry>();
    }

    [System.Serializable]
    public class ItemEntry
    {
        public string ID;
        public ItemDataSO.ItemLanguageData LanguageData;
    }
    #endregion
}
#endif
