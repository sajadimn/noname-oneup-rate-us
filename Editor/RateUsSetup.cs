using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
public static class RateUsSetup
{
    public const string MenuPath = "OneUp/Rate Us/Setup";

    static RateUsSetup()
    {
        if (Application.isBatchMode)
            return;

        EditorApplication.delayCall += AutoRun;
    }

    [MenuItem(MenuPath)]
    private static void RunFromMenu()
    {
        Debug.Log(Run() ? "OneUp Rate Us: setup done" : "OneUp Rate Us: already set up");
    }

    public static List<string> Missing()
    {
        List<string> missing = new List<string>();
        foreach (string file in RateUsAssetInstaller.Missing())
            missing.Add("File " + file);

        if (RateUsConfigInstaller.IsMissing())
            missing.Add("Config " + nameof(RateUsConfigs));

        missing.AddRange(RateUsTextInstaller.Missing());
        return missing;
    }

    public static bool Run()
    {
        bool changed = RateUsAssetInstaller.Install();
        changed |= RateUsConfigInstaller.Install();
        changed |= RateUsTextInstaller.Install();

        if (changed)
            AssetDatabase.SaveAssets();

        return changed;
    }

    private static void AutoRun()
    {
        if (EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorApplication.delayCall += AutoRun;
            return;
        }

        if (Missing().Count == 0)
            return;

        if (Run())
            Debug.Log("OneUp Rate Us: setup done");
    }
}
