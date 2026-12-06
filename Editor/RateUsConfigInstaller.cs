using System.IO;
using UnityEditor;
using UnityEngine;

public static class RateUsConfigInstaller
{
    public const string ConfigsFolder = "Assets/Settings/RateUs/Resources";

    public static bool IsMissing()
    {
        return AssetDatabase.FindAssets("t:" + nameof(RateUsConfigs)).Length == 0;
    }

    public static bool Install()
    {
        if (!IsMissing())
            return false;

        Directory.CreateDirectory(ConfigsFolder);
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
        RateUsConfigs configs = ScriptableObject.CreateInstance<RateUsConfigs>();
        AssetDatabase.CreateAsset(configs, ConfigsFolder + "/" + RateUsConfigs.ResourceName + ".asset");
        return true;
    }
}
