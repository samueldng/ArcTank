#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using System.IO;

public class BuildTools
{
    [MenuItem("ArcTank/Build/Build Android")]
    public static void BuildAndroid()
    {
        BuildPlayerOptions buildPlayerOptions = new BuildPlayerOptions();
        buildPlayerOptions.scenes = new[] { 
            "Assets/Scenes/MainMenu.unity",
            "Assets/Scenes/BattleScene.unity",
            "Assets/Scenes/InventoryScene.unity",
            "Assets/Scenes/StoreScene.unity"
        };
        buildPlayerOptions.locationPathName = "Builds/Android/ArcTank.apk";
        buildPlayerOptions.target = BuildTarget.Android;
        buildPlayerOptions.options = BuildOptions.None;
        
        BuildReport report = BuildPipeline.BuildPlayer(buildPlayerOptions);
        BuildSummary summary = report.summary;
        
        if (summary.result == BuildResult.Succeeded)
        {
            Debug.Log("Build succeeded: " + summary.totalSize + " bytes");
        }
        
        if (summary.result == BuildResult.Failed)
        {
            Debug.Log("Build failed");
        }
    }
    
    [MenuItem("ArcTank/Build/Build iOS")]
    public static void BuildIOS()
    {
        BuildPlayerOptions buildPlayerOptions = new BuildPlayerOptions();
        buildPlayerOptions.scenes = new[] { 
            "Assets/Scenes/MainMenu.unity",
            "Assets/Scenes/BattleScene.unity",
            "Assets/Scenes/InventoryScene.unity",
            "Assets/Scenes/StoreScene.unity"
        };
        buildPlayerOptions.locationPathName = "Builds/iOS";
        buildPlayerOptions.target = BuildTarget.iOS;
        buildPlayerOptions.options = BuildOptions.None;
        
        BuildReport report = BuildPipeline.BuildPlayer(buildPlayerOptions);
        BuildSummary summary = report.summary;
        
        if (summary.result == BuildResult.Succeeded)
        {
            Debug.Log("Build succeeded: " + summary.totalSize + " bytes");
        }
        
        if (summary.result == BuildResult.Failed)
        {
            Debug.Log("Build failed");
        }
    }
    
    [MenuItem("ArcTank/Build/Build Windows")]
    public static void BuildWindows()
    {
        BuildPlayerOptions buildPlayerOptions = new BuildPlayerOptions();
        buildPlayerOptions.scenes = new[] { 
            "Assets/Scenes/MainMenu.unity",
            "Assets/Scenes/BattleScene.unity",
            "Assets/Scenes/InventoryScene.unity",
            "Assets/Scenes/StoreScene.unity"
        };
        buildPlayerOptions.locationPathName = "Builds/Windows/ArcTank.exe";
        buildPlayerOptions.target = BuildTarget.StandaloneWindows64;
        buildPlayerOptions.options = BuildOptions.None;
        
        BuildReport report = BuildPipeline.BuildPlayer(buildPlayerOptions);
        BuildSummary summary = report.summary;
        
        if (summary.result == BuildResult.Succeeded)
        {
            Debug.Log("Build succeeded: " + summary.totalSize + " bytes");
        }
        
        if (summary.result == BuildResult.Failed)
        {
            Debug.Log("Build failed");
        }
    }
    
    [MenuItem("ArcTank/Build/Create Asset Bundles")]
    public static void CreateAssetBundles()
    {
        string assetBundleDirectory = "Assets/AssetBundles";
        if (!Directory.Exists(assetBundleDirectory))
        {
            Directory.CreateDirectory(assetBundleDirectory);
        }
        
        BuildPipeline.BuildAssetBundles(assetBundleDirectory, 
            BuildAssetBundleOptions.None, 
            EditorUserBuildSettings.activeBuildTarget);
            
        Debug.Log("Asset bundles created in " + assetBundleDirectory);
    }
    
    [MenuItem("ArcTank/Build/Prepare Release")]
    public static void PrepareRelease()
    {
        // This would typically include:
        // 1. Incrementing version number
        // 2. Creating builds for all platforms
        // 3. Running tests
        // 4. Creating release notes
        
        Debug.Log("Release preparation started");
        
        // Run tests
        // This would require additional setup
        
        // Create builds
        BuildAndroid();
        BuildIOS();
        BuildWindows();
        
        Debug.Log("Release preparation completed");
    }
}
#endif