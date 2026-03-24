using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using UnityEditor;
using UnityEngine;

[CreateAssetMenu(menuName = "LoogLib/ForceReSerialize",fileName = "ForceReSerialize.asset")]
public class ForceReSerialize : ScriptableObject
{
    public bool FolderMode => !string.IsNullOrWhiteSpace(folderPath);
    [ShowIf("@FolderMode")] public string filterFile;
    public string folderPath;
    public string filePath;

    [Button]
    private void DoForceReSerialize()
    {
        List<string> guilds;
        List<string> paths = new List<string>();
        if (FolderMode)
        {
            guilds = AssetDatabase.FindAssets(filterFile, new []{folderPath}).ToList();
            foreach (var uid in guilds)
            {
                var p = AssetDatabase.GUIDToAssetPath(uid);
                Debug.Log($"Detech asset {p}");
                paths.Add(p);
            }
        }

        if (!string.IsNullOrWhiteSpace(filePath))
        {
            paths.Add(filePath);
        }
        AssetDatabase.ForceReserializeAssets(paths);
    }
}
