#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.PackageManager;
using UnityEditor.PackageManager.Requests;
using UnityEngine;
using System.Collections.Generic;
using System.IO;

[InitializeOnLoad]
public static class DependencyImporter
{
    private static string ProjectSpecificKey =>
    "NNC_DependenciesInstalled_" + Application.dataPath.GetHashCode();
    private static readonly string[] AlwaysRequiredPackages =
    {
        "com.unity.nuget.newtonsoft-json"
    };

    private static ListRequest listRequest;
    private static Queue<string> missingPackages = new Queue<string>();
    private static AddRequest currentAddRequest;

    static DependencyImporter()
    {
        // Skip if we already installed dependencies before
        if (EditorPrefs.GetBool(ProjectSpecificKey, false))
            return;

        listRequest = Client.List(true);
        EditorApplication.update += CheckPackages;
    }

    private static void CheckPackages()
    {
        if (!listRequest.IsCompleted) return;

        if (listRequest.Status == StatusCode.Success)
        {
            // Check Newtonsoft
            foreach (var packageName in AlwaysRequiredPackages)
            {
                if (!IsPackageInstalled(packageName))
                    missingPackages.Enqueue(packageName);
            }

            // Check TMP package if Unity older than 2022.2
#if !UNITY_2022_2_OR_NEWER
            if (!IsPackageInstalled("com.unity.textmeshpro"))
                missingPackages.Enqueue("com.unity.textmeshpro");
#endif
        }

        // Prompt install if any package missing
        if (missingPackages.Count > 0)
        {
            if (EditorUtility.DisplayDialog(
                "Missing Required Packages",
                "This package requires the following dependencies:\n\n" +
                string.Join("\n", missingPackages) +
                "\n\nWould you like to install them now?",
                "Yes"))
            {
                InstallNextPackage();
            }
        }
        else
        {
            AssetDatabase.DeleteAsset("Assets/NNC/ThirdPartyStubs");
            AssetDatabase.Refresh();
            // No missing packages — still check TMP Essentials
            EnsureTMPEssentials();
            MarkDependenciesInstalled();
        }

        EditorApplication.update -= CheckPackages;
    }

    private static bool IsPackageInstalled(string packageName)
    {
        foreach (var package in listRequest.Result)
        {
            if (package.name == packageName) return true;
        }
        return false;
    }

    private static void InstallNextPackage()
    {
        if (missingPackages.Count == 0)
        {
            Debug.Log("All required packages installed.");
            EnsureTMPEssentials();
            return;
        }

        string pkg = missingPackages.Dequeue();
        Debug.Log($"Installing missing package: {pkg}");
        currentAddRequest = Client.Add(pkg);
        EditorApplication.update += WaitForAddRequest;
    }

    private static void WaitForAddRequest()
    {
        if (currentAddRequest == null || !currentAddRequest.IsCompleted) return;

        if (currentAddRequest.Status == StatusCode.Success)
        {
            Debug.Log($"Successfully installed: {currentAddRequest.Result.packageId}");
            
        }
        else if (currentAddRequest.Status >= StatusCode.Failure)
        {
            Debug.LogError($"Failed to install package: {currentAddRequest.Error.message}");
        }

        EditorApplication.update -= WaitForAddRequest;
        InstallNextPackage();
    }

    /// <summary>
    /// Ensures TextMeshPro Essentials are imported.
    /// </summary>
    private static void EnsureTMPEssentials()
    {
        string tmpSettingsPath = "Assets/TextMesh Pro/Resources/TMP Settings.asset";
        if (!File.Exists(tmpSettingsPath))
        {
            Debug.Log("Importing TextMeshPro Essentials...");
            EditorApplication.ExecuteMenuItem("Window/TextMeshPro/Import TMP Essential Resources");
        }
        else
        {
            Debug.Log("TextMeshPro Essentials already present.");
        }
    }

    private static void OnTMPEssentialsImported(string packageName)
    {
        AssetDatabase.importPackageCompleted -= OnTMPEssentialsImported;
        Debug.Log("TextMeshPro Essentials imported successfully.");
    }

    private static void MarkDependenciesInstalled()
    {
        EditorPrefs.SetBool(ProjectSpecificKey, true);
        Debug.Log("Dependencies installed — this check will not run again.");
    }
}
#endif