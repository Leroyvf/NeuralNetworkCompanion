using System.IO;
using UnityEngine;

public class NNC_NNDataInitializer : MonoBehaviour
{   
    private string folderName = "NeuralNets/Default/AxeWarrior";

    void Awake()
    {
        string targetFolder = Path.Combine(Application.persistentDataPath, folderName);

        if (!Directory.Exists(targetFolder))
        {
            Debug.Log("Copying default NN data to persistentDataPath...");
            CopyNNDataFromStreamingAssets(targetFolder);
        }
        else
        {
            Debug.Log("NN data already exists.");
        }
    }
    /// <summary>
    /// Copies all the json assets from the streamingassets folder to the targetFolder
    /// </summary>
    /// <param name="targetFolder"></param>
    private void CopyNNDataFromStreamingAssets(string targetFolder)
    {
        string sourceFolder = Path.Combine(Application.streamingAssetsPath, folderName);
        string[] jsonFiles = Directory.GetFiles(sourceFolder, "*.json");

        Directory.CreateDirectory(targetFolder);

        foreach (string filePath in jsonFiles)
        {
            string fileName = Path.GetFileName(filePath);
            string destPath = Path.Combine(targetFolder, fileName);
            File.Copy(filePath, destPath, overwrite: true); // true to overwrite if it exists
        }
    }
}