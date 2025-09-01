#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

public static class ItemCsvImporter
{
    // Regex that splits on commas ignoring commas inside quotes
    private static readonly Regex m_CsvSplitRegex = new Regex(",(?=(?:[^\"]*\"[^\"]*\")*[^\"]*$)");

    [MenuItem("Tools/Import Shop Items CSV -> JSONs")]
    public static void ImportCsv()
    {
        string csvPath = EditorUtility.OpenFilePanel("Select Shop Items CSV", "", "csv");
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

        string[] headers = csvData[0];
        Debug.Log($"Headers found: {string.Join(", ", headers)}");
        
        if (headers.Length < 3)
        {
            Debug.LogError("CSV must have at least ID and one localized Name/Description pair.");
            return;
        }

        // Detect languages dynamically (expecting <Lang>_Name, <Lang>_Desc)
        var m_LangDict = new Dictionary<string, List<ItemEntry>>();
        for (int j = 1; j < headers.Length; j += 2)
        {
            if (j >= headers.Length) break;
            string langCode = headers[j].Split('_')[0];
            if (!m_LangDict.ContainsKey(langCode))
                m_LangDict[langCode] = new List<ItemEntry>();
        }

        // Read data lines
        for (int i = 1; i < csvData.Count; i++)
        {
            string[] cols = csvData[i];
            
            if (cols.Length < 3) 
            {
                Debug.Log($"Skipping row {i} - not enough columns ({cols.Length})");
                continue;
            }

            string id = cols[0].Trim();
            if (string.IsNullOrEmpty(id))
            {
                Debug.Log($"Skipping row {i} - empty ID");
                continue;
            }

            // Process each language column pair
            for (int j = 1; j < headers.Length; j += 2)
            {
                if (j + 1 >= headers.Length) break;
                
                string langCode = headers[j].Split('_')[0];
                
                if (!m_LangDict.ContainsKey(langCode)) 
                {
                    Debug.Log($"Language {langCode} not found in dictionary");
                    continue;
                }

                string name = j < cols.Length ? cols[j].Trim() : "";
                string desc = (j + 1) < cols.Length ? cols[j + 1].Trim() : "";

                m_LangDict[langCode].Add(new ItemEntry
                {
                    ID = id,
                    LanguageData = new ItemDataSO.ItemLanguageData { Name = name, Description = desc }
                });
                
                Debug.Log($"Added item to {langCode}: ID={id}, Name={name}");
            }
        }

        // Output directory
        string outputDir = Path.Combine(Application.streamingAssetsPath, "Languages");
        if (!Directory.Exists(outputDir))
            Directory.CreateDirectory(outputDir);

        // Save JSON per language
        foreach (var kvp in m_LangDict)
        {
            string langCode = kvp.Key;
            ItemDataWrapper wrapper = new ItemDataWrapper();
            wrapper.Items.AddRange(kvp.Value);

            string json = JsonUtility.ToJson(wrapper, true);
            string outPath = Path.Combine(outputDir, $"{langCode}_Items.json");
            File.WriteAllText(outPath, json);

            Debug.Log($"Generated {outPath} with {wrapper.Items.Count} items.");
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
}
#endif
