using System;
using System.Collections.Generic;
using ScriptableObjectArchitecture;
using SpaceShip.Core;
using UnityEngine;

namespace LoogLib
{
    public class LocalStorage : MonoBehaviour
    {
        public List<LocalDataConfig> configs;
        private List<Action> callbackValueChanged;
        public GameDatabase gameDatabase;

        // NEW: chặn callback khi đang nhập dữ liệu hàng loạt (cloud -> local)
        private bool _suppressValueChanged;

        void Awake()
        {
            DontDestroyOnLoad(gameObject);
        }

        void Start(){}

        void OnEnable()
        {
            callbackValueChanged = new List<Action>();
            for (int i = 0; i < configs.Count; i++)
            {
                var localI = i;
                Action a = () => { OnValueChanged(localI); };
                callbackValueChanged.Add(a);
                configs[i].dataVariable.AddListener(a);
                configs[i].dataHanlder.Load(configs[i]);
                if (configs[i].eventLoadDoneFirstTime)
                    configs[i].eventLoadDoneFirstTime.Raise();
            }
        }

        void OnDisable()
        {
            for (int i = configs.Count - 1; i >= 0; i--)
            {
                var a = callbackValueChanged[i];
                configs[i].dataVariable.RemoveListener(a);
                callbackValueChanged.RemoveAt(i);
            }
        }

        public void OnValueChanged(int index)
        {
            if (_suppressValueChanged) return; // NEW: tránh vòng lặp save khi import cloud

            if (configs != null && configs.Count > index)
            {
                if (configs[index].dataHanlder != null)
                {
                    configs[index].dataHanlder.OnValueChanged(configs[index]);
                }
            }
        }

        // NEW: dùng khi import dữ liệu từ cloud
        public void BeginBulkUpdate() => _suppressValueChanged = true;
        public void EndBulkUpdate() => _suppressValueChanged = false;
    }

    [System.Serializable]
    public class LocalDataConfig
    {
        public string key;
        public BaseVariable dataVariable;
        [SerializeReference] public DataHandler dataHanlder;

        public GameEvent eventLoadDoneFirstTime;

        [SerializeReference] public ProcessDataAfterLoad[] processAfterLoad;
    }

    public abstract class DataHandler
    {
        public void OnValueChanged(LocalDataConfig cf) => OnDataChanged(cf);
        public void Save(LocalDataConfig cf) => SaveData(cf);

        public void Load(LocalDataConfig cf)
        {
            LoadData(cf);
            if (cf.processAfterLoad != null)
            {
                foreach (var p in cf.processAfterLoad)
                {
                    p.OnDataLoad(cf.dataVariable);
                }
            }
        }

        protected abstract void OnDataChanged(LocalDataConfig cf);
        protected abstract void SaveData(LocalDataConfig cf);
        protected abstract void LoadData(LocalDataConfig cf);
    }

    public class ES3DataHanlder : DataHandler
    {
        bool skipSave = false;

        protected override void OnDataChanged(LocalDataConfig cf)
        {
            Save(cf);
        }

        protected override void SaveData(LocalDataConfig cf)
        {
            if (skipSave) { skipSave = false; return; }

            Debug.Log($"Save Data {cf.dataVariable.name}");
            ES3.Save(cf.key, cf.dataVariable.BaseValue);
            // ➜ Báo CloudSyncBridge để debounce up snapshot
            /*if (CloudSyncBridge.Instance != null)
                CloudSyncBridge.Instance.NotifyLocalChanged();*/
        }

        protected override void LoadData(LocalDataConfig cf)
        {
            if (ES3.KeyExists(cf.key))
            {
                var data = ES3.Load(cf.key);
                skipSave = true; // tránh save lại ngay sau khi set
                cf.dataVariable.BaseValue = data;
            }
        }
    }

    public interface ProcessDataAfterLoad
    {
        void OnDataLoad(BaseVariable dataVariable);
    }
}
