using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Localization;
using UnityEngine;
using UnityEngine.Localization.Tables;

public static class RateUsTextInstaller
{
    public const string TableName = "UI";
    public const string EnglishLocale = "en-US";
    public const string PersianLocale = "fa-IR";

    public static readonly RateUsText[] Texts =
    {
        new RateUsText("OK", "Ok", "باشه"),
        new RateUsText("RATE_US_TITLE", "Give stars to the game", "به بازی چند ستاره می دی؟")
    };

    public static List<string> Missing()
    {
        List<string> missing = new List<string>();
        StringTableCollection collection = LocalizationEditorSettings.GetStringTableCollection(TableName);
        if (collection == null)
            return missing;

        foreach (RateUsText text in Texts)
        {
            foreach (string locale in new[] { EnglishLocale, PersianLocale })
            {
                StringTable table = collection.GetTable(locale) as StringTable;
                if (table != null && string.IsNullOrEmpty(table.GetEntry(text.Key)?.Value))
                    missing.Add(TableName + " " + locale + " " + text.Key);
            }
        }

        return missing;
    }

    public static bool Install()
    {
        StringTableCollection collection = LocalizationEditorSettings.GetStringTableCollection(TableName);
        if (collection == null)
        {
            Debug.LogWarning("OneUp Rate Us: no " + TableName + " table, texts not added");
            return false;
        }

        bool changed = false;
        foreach (RateUsText text in Texts)
        {
            changed |= AddText(collection, EnglishLocale, text.Key, text.English);
            changed |= AddText(collection, PersianLocale, text.Key, text.Persian);
        }

        if (changed)
        {
            EditorUtility.SetDirty(collection.SharedData);
            AssetDatabase.SaveAssets();
        }

        return changed;
    }

    private static bool AddText(StringTableCollection collection, string locale, string key, string value)
    {
        StringTable table = collection.GetTable(locale) as StringTable;
        if (table == null || !string.IsNullOrEmpty(table.GetEntry(key)?.Value))
            return false;

        table.AddEntry(key, value);
        EditorUtility.SetDirty(table);
        return true;
    }
}
