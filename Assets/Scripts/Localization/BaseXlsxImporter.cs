#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Xml;

public static class BaseXlsxImporter
{
    #region Public Methods
    public static List<string[]> ParseXlsxFile(string filePath)
    {
        List<string[]> result = new();
        
        try
        {
            using FileStream stream = File.Open(filePath, FileMode.Open, FileAccess.Read);
            using ZipArchive archive = new(stream, ZipArchiveMode.Read);
            
            ZipArchiveEntry workbookEntry = archive.GetEntry("xl/workbook.xml");
            if (workbookEntry == null)
            {
                Debug.LogError("Invalid XLSX file: workbook.xml not found");
                return result;
            }

            List<string> worksheetNames = GetWorksheetNames(workbookEntry);
            int selectedIndex = SelectWorksheet(worksheetNames);
            if (selectedIndex == -1) return result;

            Dictionary<int, string> sharedStrings = LoadSharedStrings(archive);
            ParseWorksheetData(archive, selectedIndex, sharedStrings, result);
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Error parsing XLSX file: {e.Message}");
        }
        
        return result;
    }

    public static bool ValidateXlsxFile(string filePath)
    {
        if (string.IsNullOrEmpty(filePath) || Path.GetExtension(filePath).ToLower() != ".xlsx")
        {
            Debug.LogError("Please select an XLSX file.");
            return false;
        }
        return true;
    }

    public static void EnsureOutputDirectory()
    {
        string outputDir = Path.Combine(Application.streamingAssetsPath, "Languages");
        if (!Directory.Exists(outputDir))
            Directory.CreateDirectory(outputDir);
    }
    #endregion

    #region Helper Methods
    private static XmlNamespaceManager CreateNamespaceManager(XmlDocument doc)
    {
        XmlNamespaceManager namespaceManager = new(doc.NameTable);
        namespaceManager.AddNamespace("x", "http://schemas.openxmlformats.org/spreadsheetml/2006/main");
        return namespaceManager;
    }

    private static List<string> GetWorksheetNames(ZipArchiveEntry workbookEntry)
    {
        List<string> worksheetNames = new();
        using Stream workbookStream = workbookEntry.Open();
        XmlDocument workbookDoc = new();
        workbookDoc.Load(workbookStream);
        
        XmlNamespaceManager namespaceManager = CreateNamespaceManager(workbookDoc);
        XmlNodeList sheets = workbookDoc.SelectNodes("//x:sheet", namespaceManager);
        
        foreach (XmlNode sheet in sheets)
        {
            string name = sheet.Attributes["name"]?.Value ?? "Sheet";
            worksheetNames.Add(name);
        }
        
        return worksheetNames;
    }

    private static int SelectWorksheet(List<string> worksheetNames)
    {
        if (worksheetNames.Count <= 1) return 0;

        int selectedIndex = EditorUtility.DisplayDialogComplex(
            "Select Worksheet",
            $"The Excel file contains {worksheetNames.Count} worksheets:\n{string.Join(", ", worksheetNames)}\n\nSelect which one to import:",
            worksheetNames[0],
            worksheetNames[1],
            "Cancel"
        );
        
        return selectedIndex == 2 ? -1 : selectedIndex;
    }

    private static Dictionary<int, string> LoadSharedStrings(ZipArchive archive)
    {
        Dictionary<int, string> sharedStrings = new();
        ZipArchiveEntry sharedStringsEntry = archive.GetEntry("xl/sharedStrings.xml");
        if (sharedStringsEntry == null) return sharedStrings;

        using Stream sharedStringsStream = sharedStringsEntry.Open();
        XmlDocument sharedStringsDoc = new();
        sharedStringsDoc.Load(sharedStringsStream);
        
        XmlNamespaceManager namespaceManager = CreateNamespaceManager(sharedStringsDoc);
        XmlNodeList stringItems = sharedStringsDoc.SelectNodes("//x:si", namespaceManager);
        
        for (int i = 0; i < stringItems.Count; i++)
        {
            var textNode = stringItems[i].SelectSingleNode(".//x:t", namespaceManager);
            sharedStrings[i] = textNode?.InnerText ?? "";
        }
        
        return sharedStrings;
    }

    private static void ParseWorksheetData(ZipArchive archive, int selectedIndex, Dictionary<int, string> sharedStrings, List<string[]> result)
    {
        string worksheetPath = $"xl/worksheets/sheet{selectedIndex + 1}.xml";
        ZipArchiveEntry worksheetEntry = archive.GetEntry(worksheetPath);
        if (worksheetEntry == null)
        {
            Debug.LogError($"Worksheet {worksheetPath} not found");
            return;
        }

        using Stream worksheetStream = worksheetEntry.Open();
        XmlDocument worksheetDoc = new();
        worksheetDoc.Load(worksheetStream);
        
        XmlNamespaceManager namespaceManager = CreateNamespaceManager(worksheetDoc);
        XmlNodeList rows = worksheetDoc.SelectNodes("//x:row", namespaceManager);
        
        foreach (XmlNode row in rows)
        {
            XmlNodeList cells = row.SelectNodes("x:c", namespaceManager);
            if (cells.Count == 0) continue;

            int maxCol = GetMaxColumnIndex(cells);
            string[] rowData = new string[maxCol + 1];
            
            foreach (XmlNode cell in cells)
            {
                ProcessCell(cell, namespaceManager, sharedStrings, rowData);
            }
            
            result.Add(rowData);
        }
    }

    private static int GetMaxColumnIndex(XmlNodeList cells)
    {
        int maxCol = 0;
        foreach (XmlNode cell in cells)
        {
            string cellRef = cell.Attributes["r"]?.Value ?? "";
            int colIndex = GetColumnIndex(cellRef);
            if (colIndex > maxCol) maxCol = colIndex;
        }
        return maxCol;
    }

    private static void ProcessCell(XmlNode cell, XmlNamespaceManager namespaceManager, Dictionary<int, string> sharedStrings, string[] rowData)
    {
        string cellRef = cell.Attributes["r"]?.Value ?? "";
        int colIndex = GetColumnIndex(cellRef);
        
        string cellType = cell.Attributes["t"]?.Value ?? "";
        XmlNode valueNode = cell.SelectSingleNode("x:v", namespaceManager);
        string value = valueNode?.InnerText ?? "";
        
        if (cellType == "s" && int.TryParse(value, out int stringIndex))
        {
            rowData[colIndex] = sharedStrings.ContainsKey(stringIndex) ? sharedStrings[stringIndex] : "";
        }
        else
        {
            rowData[colIndex] = value;
        }
    }

    private static int GetColumnIndex(string cellReference)
    {
        if (string.IsNullOrEmpty(cellReference)) return 0;
        
        int index = 0;
        foreach (char c in cellReference)
        {
            if (char.IsLetter(c))
                index = index * 26 + (char.ToUpper(c) - 'A' + 1);
            else
                break;
        }
        return index - 1;
    }
    #endregion
}
#endif