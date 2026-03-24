using System;
using System.Collections.Generic;
using System.Linq;
using EazyEngine.Core;
using ScriptableObjectArchitecture;
using SdkService.Runtime;
using Sirenix.OdinInspector;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using UnityEngine.Scripting;
using SerializationUtility = Sirenix.Serialization.SerializationUtility;

namespace SpaceShip.Core
{
    [CreateAssetMenu]
    public class GameDatabase : EazyEngine.Core.GlobalConfig<GameDatabase>
    {
        public PlayerDataVariable playerDataVariable;
        public string URI;
        public PlayerDataVariable dataPlayer => playerDataVariable;
        

        public List<BaseAbstractItem> categories;
        public List<BaseAbstractItem> items;
        public List<CategoryAndItems> categoryAndItems;
        public SdkSetting sdkSettings;
        public BaseItem goldItem;
        public BaseItem goblinGoldItem;
        public BaseItem gemItem;
        public BaseItem energyItem;
        public BaseItem expItem;
        public BaseItem missionPoint;

#if UNITY_EDITOR

        private void CheckAndReloadData()
        {
            string[] guids = AssetDatabase.FindAssets("t:" + typeof(BaseAbstractItem).Name);
            items.RemoveAll(x => x == null);
            var existsGuids = items.Select(GetGuid).ToList();
            foreach (var g in guids)
            {
                var so = AssetDatabase.LoadAssetAtPath<BaseAbstractItem>(AssetDatabase.GUIDToAssetPath(g));
                if (so.ignore) continue;
                if (existsGuids.FirstOrDefault(x => Equals(x, g)) == null)
                {
                    bool userClickOk = EditorUtility.DisplayDialog(
                        "GameDatabase Changed",
                        "Thực hiện reload lại scriptable database?",
                        "Yes",
                        "No"
                    );

                    if (userClickOk)
                    {
                        // Code to execute if user clicked "Yes"
                        Debug.Log("User clicked Yes");
                        ReloadData();
                        EditorUtility.SetDirty(this);
                        AssetDatabase.SaveAssetIfDirty(this);
                    }
                    else
                    {
                        // Code to execute if user clicked "No"
                        Debug.Log("User clicked No");
                    }

                    return;
                }
            }

            Debug.Log("User clicked CheckAndReloadData");
        }

        private string GetGuid(BaseAbstractItem obj)
        {
            string assetPath = AssetDatabase.GetAssetPath(obj);
            string guid = AssetDatabase.AssetPathToGUID(assetPath);
            return guid;
        }

        [Button]
        public void ReloadData()
        {
            items.Clear();
            string[] guids = AssetDatabase.FindAssets("t:" + typeof(BaseAbstractItem).Name);
            if (guids.Length == items.Count)
            {
                Debug.LogWarning("Skip reload because no change about number item");
                return;
            }

            foreach (string guid in guids)
            {
                string assetPath = AssetDatabase.GUIDToAssetPath(guid);
                BaseAbstractItem scriptableObject = AssetDatabase.LoadAssetAtPath<BaseAbstractItem>(assetPath);

                if (scriptableObject != null && scriptableObject.ignore == false)
                {
                    // Do something with the found ScriptableObject, or simply log its name/path
                    // Debug.Log("Found MyScriptableObject: " + scriptableObject.name + " at path: " + assetPath);
                    if (!items.Contains(scriptableObject))
                        items.Add(scriptableObject);
                }
            }

            SplitToCategory();
        }

#endif
        private void SplitToCategory()
        {
            categories = items.Where(x => x is CategoryItem).ToList();
            categoryAndItems = new List<CategoryAndItems>();
            foreach (var cat in categories)
            {
                categoryAndItems.Add(new CategoryAndItems()
                {
                    categoryItems = cat,
                    items = items.Where(x => x.category == cat).ToList()
                });
            }
        }

        public T GetItem<T>(string item, string category = "") where T : BaseAbstractItem
        {
            if (!string.IsNullOrWhiteSpace(category))
            {
                for (int i = 0; i < categories.Count; i++)
                {
                    if (categories[i].ID == category)
                    {
                        return (T)categoryAndItems[i].items.FirstOrDefault(x => x is T && x.ID == item);
                    }
                }
            }
            
            return (T)(items.FirstOrDefault(x => x.ID == item && x is T));
        }

        public T[] GetItems<T>(string category = "") where T : BaseAbstractItem
        {
            if (!string.IsNullOrWhiteSpace(category))
            {
                for (int i = 0; i < categories.Count; i++)
                {
                    if (categories[i].ID == category)
                    {
                        var result = categoryAndItems[i].items.Where(x => x is T)?.Cast<T>().ToArray();
                        return result as T[];
                    }
                }
            }

            return (items.Where(x => x is T)?.Cast<T>().ToArray());
        }

        #region sub es 3

        [BoxGroup("App Config")] public ES3Defaults subSettings;


        private Dictionary<string, object> cacheData;
        [NonSerialized] private bool _isDataSafe;

        public Dictionary<String, object> CacheData
        {
            get
            {
                if (cacheData == null)
                {
                    cacheData = new Dictionary<string, object>();
                }

                return cacheData;
            }
        }

        public bool IsStoreDataExistsKey(string key)
        {
            return CacheData.ContainsKey(key) || ES3.KeyExists(key, subSettings.settings);
        }

        private void CheckDataSafe()
        {
            if (_isDataSafe) return;
            try
            {
                ES3.Load("testSafe", 0, subSettings.settings);
            }
            catch (Exception e)
            {
                Debug.LogError("Data is not safe");
                ES3.DeleteFile(subSettings.settings);
            }

            _isDataSafe = true;
        }

        public T LoadData<T>(string key, T data)
        {
            CheckDataSafe();
            if (!CacheData.ContainsKey(key))
            {
                var value = ES3.Load(key, data, subSettings.settings);

                CacheData.Add(key, value);
                return value;
            }

            return (T)CacheData[key];
        }

        public void SaveData<T>(string key, T data)
        {
            CheckDataSafe();
            if (!CacheData.ContainsKey(key))
            {
                CacheData.Add(key, data);
            }
            else
            {
                CacheData[key] = data;
            }

            ES3.Save(key, data, subSettings.settings);
        }

        public void DeleteData(string key)
        {
            CheckDataSafe();
            if (CacheData.ContainsKey(key)){
            
                CacheData.Remove(key);
            }
            ES3.DeleteKey(key);
        }

        public string LoadString(string key, string data)
        {
            CheckDataSafe();
            if (!CacheData.ContainsKey(key))
            {
                var value = ES3.LoadString(key, data, subSettings.settings.path);

                CacheData.Add(key, value);
                return value;
            }

            return (string)CacheData[key];
        }

        #endregion


        public void ClaimGold(int quantity)
        {
            playerDataVariable.Value.inventory.AddItem(goldItem, quantity);
        }

        public void ClaimGem(int quantity)
        {
            playerDataVariable.Value.inventory.AddItem(gemItem, quantity);
        }

        /*public void ClaimFragment(int quantity, int index)
        {
            if (index >= 0 && index < equipmentMaterials.Length)
            {
                playerDataVariable.Value.inventory.AddItem(equipmentMaterials[index], quantity);
            }
        }

        public ShowSupplyBoxDataVariable showSupplyBoxDataVariable;
        public void OpenSupplyBox(bool isEpic, List<SlotInventory> slot = null)
        {
            showSupplyBoxDataVariable.Value = new ShowSupplyBoxData()
            {
                isEpic = isEpic,
                slotInventory = slot
            };
        }*/

        #region gc
        [BoxGroup("Custom GarbageCollector")]
        public bool customGc = true;
        [BoxGroup("Custom GarbageCollector")]
        public ulong timeGcCollectIncremental = 1000000000;
        [BoxGroup("Custom GarbageCollector")]
        public bool useIncrementalCollect = false;

        public void SetStatusGcCollect(bool isOn)
        {
            if (!customGc) return;
#if UNITY_EDITOR
            Debug.LogFormat("Set Status GC {0}", isOn);
#endif
#if !UNITY_EDITOR
            if (!isOn)
            {
                GarbageCollector.GCMode = GarbageCollector.Mode.Disabled;
            }
            else
            {
                GarbageCollector.GCMode = GarbageCollector.Mode.Enabled;
            // Profiler.BeginSample("GC Custom");
if(useIncrementalCollect){
                GarbageCollector.CollectIncremental(timeGcCollectIncremental);
}else{
                System.GC.Collect();
}
            // Profiler.EndSample();
            }
#endif
        }
        #endregion

        #region bansheed database load

#if UNITY_EDITOR
        [BoxGroup("Import Database")] string folderPath = "Assets/_Game";

        // [ListDrawerSettings(ShowFoldout = true,ShowIndexLabels = true, ListElementLabelName = "Label")]
        [BoxGroup("Import Database")] public List<DatabaseImportOption> databaseImportOption;

        [BoxGroup("Import Database")] public List<DatabaseImportFeature> findFeatureImports;

        [BoxGroup("Import Database")]
        [Button]
        private void FindFeatureImport(string filter)
        {
            findFeatureImports = new List<DatabaseImportFeature>();
            foreach (var o in databaseImportOption)
            {
                foreach (var f in o.features)
                {
                    if (f.feature.IndexOf(filter, StringComparison.CurrentCultureIgnoreCase) >= 0 ||
                        f.description.IndexOf(filter, StringComparison.CurrentCultureIgnoreCase) >= 0)
                    {
                        findFeatureImports.Add(f);
                    }
                }
            }
        }

        [BoxGroup("Import Database")]
        [Button]
        public void TickAll()
        {
            foreach (var o in databaseImportOption)
            {
                foreach (var f in o.features)
                {
                    f.isImport = true;
                }
            }
        }

        [BoxGroup("Import Database")]
        [Button]
        public void UnTickAll()
        {
            foreach (var o in databaseImportOption)
            {
                foreach (var f in o.features)
                {
                    f.isImport = false;
                }
            }
        }

        [BoxGroup("Import Database")]
        [Button]
        public void ScanDatabaseImport()
        {
            Debug.Log("Scan Database Import");
            var oldOptions = (List<DatabaseImportOption>)SerializationUtility.CreateCopy(databaseImportOption);
            string[] guids = AssetDatabase.FindAssets("t:" + typeof(ScriptableObject).Name, new[] { folderPath });
            databaseImportOption = new List<DatabaseImportOption>();
            foreach (string guid in guids)
            {
                string assetPath = AssetDatabase.GUIDToAssetPath(guid);
                ScriptableObject scriptableObject = AssetDatabase.LoadAssetAtPath<ScriptableObject>(assetPath);

                if (scriptableObject is not IDatabaseLoad databaseLoad) continue;
                var newOption = new DatabaseImportOption();
                newOption.owner = databaseLoad;
                newOption.reference = databaseLoad as ScriptableObject;
                var prevConfig = oldOptions.FirstOrDefault(x => x.owner == newOption.owner);
                var allFeatures = databaseLoad.GetFeatures();
                var allFeatureDes = databaseLoad.GetDesFeatures();
                int count = 0;
                foreach (var f in databaseLoad.GetFeatures())
                {
                    var prev = prevConfig?.features.FirstOrDefault(x => x.feature == f);
                    newOption.features.Add(new DatabaseImportFeature()
                    {
                        feature = f,
                        description = (allFeatureDes?.Count ?? 0) > count ? allFeatureDes[count] : "",
                        isImport = prev?.isImport ?? false
                    });
                    Debug.Log($"New Options {f} {prev} {(prev?.isImport ?? false)}");
                    count++;
                }

                databaseImportOption.Add(newOption);
            }
        }

        [BoxGroup("Import Database")]
        [Button]
        public void PerformDatabaseImport()
        {
            foreach (var option in databaseImportOption)
            {
                foreach (var feature in option.features)
                {
                    if (feature.isImport)
                    {
                        option.owner.LoadDatabase(feature.feature);
                    }
                }
            }
        }

#endif

        #endregion
    }

    [Serializable]
    public class CategoryAndItems
    {
        public BaseAbstractItem categoryItems;
        public List<BaseAbstractItem> items;
    }

    [System.Serializable]
    public class DatabaseImportOption
    {
        public string Label => owner?.GetType().Name ?? "None Owner";
        public IDatabaseLoad owner;
        [ReadOnly] public ScriptableObject reference;

        [ListDrawerSettings(ShowFoldout = true, ShowIndexLabels = true, ListElementLabelName = "Label")]
        public List<DatabaseImportFeature> features = new();
    }

    [System.Serializable]
    public class DatabaseImportFeature
    {
        public string Label => feature + (isImport ? " (Import)" : " (Skip)");

        [InfoBox("@GetInfoText()", InfoMessageType = InfoMessageType.Info, VisibleIf = "@IsShowTooltip")]
        [ReadOnly]
        public string feature;

        public bool isImport = true;
        [HideInInspector] public string description;

        public bool IsShowTooltip => !string.IsNullOrWhiteSpace(description);

        public string GetInfoText()
        {
            return description;
        }
    }

    public interface IDatabaseLoad
    {
        public List<string> GetFeatures();
        public List<string> GetDesFeatures();
        public void LoadDatabase(string feature);
    }
}