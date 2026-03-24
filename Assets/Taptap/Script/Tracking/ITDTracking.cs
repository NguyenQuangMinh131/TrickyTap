using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
//using AppsFlyerSDK;
#if HAS_FIREBASE_SDK
using Firebase.Analytics;
#endif
using MoreMountains.Tools;
using ScriptableObjectArchitecture;
using SdkService.Components.Tracking;
using SdkService.Runtime;
using Sirenix.OdinInspector;
using SpaceShip.Core;
using UnityEngine;
/*using ZUnityIAP;*/

namespace SpaceShip.Tracking
{
    public class ITDTracking : MonoBehaviour
        /*, MMEventListener<StartPlayEvent>
        , MMEventListener<ResultWinEvent>
        , MMEventListener<ResultLoseEvent>
        , MMEventListener<FirstWinMapEvent>*/
        , MMEventListener<AdImpressionGotRewardEvent>
        /*, MMEventListener<InfoCharacterChanged>
        , MMEventListener<AccountLevelUpEvent>
        , MMEventListener<TrackingCommandSendData>
        , MMEventListener<ReRollCardEvent>
        , MMEventListener<MissionData.MissionCompletedEvent>
        , MMEventListener<IapPurchaseDoneEvent>
        , MMEventListener<AfterUnlockMapEvent>
        , MMEventListener<BehaviorInventoryEvent>*/
    {
        public struct EVENT_NAME
        {
            public const string RESUME_SELECT = "RESUME_SELECT";
            public const string RESUME_SHOW = "RESUME_SHOW";
            public const string ABILITY_SHOW = "ABILITY_SHOW";
            public const string ABILITY_SELECT = "ABILITY_SELECT";
            public const string ABILITY_SUPREME_SELECT = "ABILITY_SUPREME_SELECT";
            public const string ABILITY_EVO_SELECT = "ABILITY_EVO_SELECT";
            public const string ABILITY_SUPREME_SHOW = "ABILITY_SUPREME_SHOW";
            public const string WAVE_START = "WAVE_START";
            public const string WAVE_END = "WAVE_END";
            public const string HP_LOST = "LOST_HP";
            public const string GAME_WIN = "GAME_WIN";
            public const string GAME_LOSE = "GAME_LOSE";
            public const string WAVE_COMPLETED = "WAVE_COMPLETED";
            public const string PRESS_HOME_BTN = "PRESS_HOME_BTN";
            public const string MAP_START = "MAP_START";
            public const string MAP_END = "MAP_END";
            public const string BUY_RESOURCE = "BUY_RESOURCE";
            public const string EARN_RESOURCE = "EARN_RESOURCE";
            public const string SPENT_RESOURCE = "SPENT_RESOURCE";
            public const string DAILY_MISSION = "DAILY_MISSION";
            public const string FIRST_WIN = "FIRST_WIN";
            public const string FIRST_PLAY = "FIRST_PLAY";
            public const string EQUIPMENT_UPGRADE = "EQUIPMENT_UPGRADE";
            public const string AD_REWARD = "AD_REWARD";
            public const string AD_IMPRESSION = "AD_IMPRESSION";
            public const string HERO_UPGRADE = "HERO_UPGRADE";
            public const string PUZZLE_PATH_EVALUTED = "PUZZLE_PATH_EVALUTED";
            public const string SPECIAL_SKILL_USED = "SPECIAL_SKILL_USED";
            public const string IAP_OFFER_SHOWN = "IAP_OFFER_SHOWN";
        }

        public struct EVENT_PARAM
        {
            public const string ADS_LOCATION = "location";
            public const string MAP = "map";
            public const string MAP_ID = "MAP_ID";
            public const string WAVE_ID = "WAVE_ID";
            public const string HP_RATE = "HP_RATIO";
            public const string TIME = "TIME";
            public const string SKILL_SET = "skillSet";
            public const string ENEMY = "ENEMY";
            public const string ABILITY_ID = "abilityId";
            public const string ABILITY_NAME = "abilityName";
            public const string ABILITY_LEVEL = "abiLevel";
            public const string UPGRADE_ID = "UPGRADE_ID";
            public const string RESUME_CONTINUE = "continue";
            public const string ABILITY_ACTIVE_ID = "ABILITY_ACTIVE_ID";
            public const string ABILITY_ACTIVE_LEVEL = "ABILITY_ACTIVE_LEVEL";
            public const string ABILITY_PASSIVE_ID = "ABILITY_PASSIVE_ID";
            public const string ABILITY_PASSIVE_LEVEL = "ABILITY_PASSIVE_LEVEL";
            public const string EQUIPMENT_ID = "EQUIPMENT_ID";
            public const string EQUIPMENT_LEVEL = "EQUIPMENT_LEVEL";
            public const string POWER = "POWER";
            public const string HP = "HP";
            public const string STAGE_ID = "STAGE_ID";
            public const string WIN = "WIN";
            public const string REROLL = "REROLL";
            public const string ABILITY_ID_SHOW = "abilityId_show";
            public const string ABILITY_ID_SELECT = "abilityId_select";
            public const string NAME = "BTN_NAME";
            public const string ITEM_CATEGORY = "ITEM_CATEGORY";
            public const string ITEM_ID = "ITEM_ID";
            public const string SOURCE_ID = "SOURCE_ID";
            public const string RESOURCE_VALUE = "VALUE";
            public const string REMAINING_VALUE = "REMAINING_VALUE";
            public const string TOTAL_EARNED_VALUE = "TOTAL_VALUE";
            public const string TOTAL_BOUGHT_VALUE = "TOTAL_VALUE";
            public const string TOTAL_SPENT_VALUE = "TOTAL_VALUE";
            public const string MISSION_ID = "MISSION_ID";
            public const string INVENTORY_ACTION = "action";
            public const string LEVEL = "level";
            public const string RARITY = "RARITY";
            public const string GAME_MODE = "GAME_MODE";
        }

        public struct EVENT_PARAM_VALUE
        {
            public const string BTN_BATTLE_PASS = "battlePass";
            public const string BTN_EQUIPMENT = "equipment";
            public const string BTN_SHOP = "shop";
            public const string BTN_TALENT_TREE = "talentTree";
            public const string BTN_IDLE_REWARD = "idleReward";
            public const string BTN_CHAPTER_REWARD = "chapterReward";
            public const string BTN_DAILY_MISSION = "mission";
            public const string BTN_GROWTH_FUND = "growthFund";
            public const string BTN_MONTHLY_CARD = "monthlyCard";
            public const string BTN_DAILY_REWARD = "dailyReward";
            public const string BTN_SPECIAL_MODE = "specialMode";
            public const string BTN_DAILY_PACK = "dailyPack";
            public const string BTN_BAG = "bag";
            public const string BTN_EVENT = "event";
        }


        public struct FirebasePropKey
        {
            public const string DEVICE_ID = "device_id";
            public const string CREATE_DATE = "created_timestamp";
            public const string ONLINE_TIME = "online_time";
            public const string MAX_STAGE = "max_stage";
            public const string TOTAL_ADS_VIEW = "totalAdsView";
            public const string TOTAL_ADS_REVENUE = "totalAdsRevenue";
            public const string APPSFLYER_ID = "appsflyer_id";

            public const string IAP_COUNT = "iap_count";
            public const string IAA_COUNT = "iaa_count";
            public const string IAP_CURRENCY = "iap_currency";
            public const string IAP_REVENUE = "iap_revenue";
            public const string IAA_REVENUE = "iaa_revenue";
            public const string REMAINING_GOLD = "remaining_gold";
            public const string TOTAL_GOLD_EARN = "total_gold_earn";
            public const string REMAINING_GEM = "remaining_gem";
            public const string TOTAL_GEM_EARN = "total_gem_earn";
            public const string ACCOUNT_LEVEL = "level";
            public const string HIGHEST_POWER = "power";
            public const string HIGHEST_HP = "hp";
        }

        public struct PlayerPrefKey
        {
            public const string TOTAL_ADS_VIEW = "totalAdsView";
            public const string TOTAL_ADS_REVENUE = "totalAdsRevenue";
            public const string ONLINE_TIME = "onlineTime";
            public const string FIRST_OPEN = "firstOpen";
        }

        public static ITDTracking Instance;

        public GameEvent eventDataReady;
        
        public List<ItemsAndCategory> trackingItemsAndCategory = new();

        private float _trackingPlayTime;

        private void Awake()
        {
            Instance = this;
            TrackingService.OnBeforeLog += BeforeLogEvent;
            _actionQueue = new Queue<Action>();
            //_dataTracking = DataPlayer.alldata.DataTracking;
#if HAS_FIREBASE_SDK
            if (TrackingService.Instance == null || !FirebaseTracking.isReady)
            {
                FirebaseTracking.OnFirebaseInitSuccess += OnFirebaseInitSuccess;
            }
            else
            {
                OnFirebaseInitSuccess();
            }
#endif

            OnDataReady();
            eventDataReady.AddListener(OnDataReady);

            foreach (var trackingItem in trackingItemsAndCategory)
            {
                trackingItem?.BuildItemsSet();
            }
        }

        public Queue<Action> _actionQueue = new Queue<Action>();
        public int maxActionPerFrame = 10;
        private void Update()
        {
            if(!_startLogging) return;

            int countAction = 0;
            while(_actionQueue.Count > 0 && countAction < maxActionPerFrame)
            {
                _actionQueue.Dequeue().Invoke();
                countAction++;
            }
    
            /*int propSet = 0;
            while(_propInfoQueue.Count > 0 && propSet < maxPropSetPerFrame)
            {
                var e = _propInfoQueue.Dequeue();
                FirebaseAnalytics.SetUserProperty(e.key,e.value);
                propSet++;
            }

            if (_propInfoQueue.Any())
            {
                return;
            }
            int eventSent = 0;
            while(_queueLogEvent.Count > 0 && eventSent < maxEventSentPerFrame)
            {
                var e = _queueLogEvent.Dequeue();
                TrackingService.Instance.LogEvent(e.eventName,e.dictValue,e.sdkType);
                eventSent++;
            }*/

        }

        private void OnDestroy()
        {
            eventDataReady.RemoveListener(OnDataReady);
            GameDatabase.Instance.playerDataVariable.RemoveListener(OnPlayerDataChanged);
        }

        private bool _startLogging;
        private void OnFirebaseInitSuccess()
        {
            Debug.Log("After Firebase Init success");
            StartCoroutine(StartSetProp());
            _startLogging = true;
        }

        private void OnDataReady()
        {
            eventDataReady.RemoveListener(OnDataReady);
            
            GameDatabase.Instance.playerDataVariable.AddListener(OnPlayerDataChanged);
        }


        private void OnPlayerDataChanged()
        {
            /*if (PlayerDataVariable.allowSave)
            {
                DataPlayer.SaveData();
            }*/
        }

        

        private bool delaySaveData;

        private void StartDelaySaveData()
        {
            if (!delaySaveData)
            {
                delaySaveData = true;
                StartCoroutine(DelaySaveData());
            }
        }

        private IEnumerator DelaySaveData()
        {
            yield return new WaitForFixedUpdate();
            //DataPlayer.SaveData();
            delaySaveData = false;
        }
        

        private bool delaySaveResourceTracking;


        private IEnumerator StartSetProp()
        {
            yield return new WaitForEndOfFrame();
            MyFirebaseManager.SetFirebaseProperty(FirebasePropKey.IAA_COUNT, TotalAdsView.ToString());
            MyFirebaseManager.SetFirebaseProperty(FirebasePropKey.IAA_REVENUE, TotalAdsRevenue);
            /*MyFirebaseManager.SetFirebaseProperty(FirebasePropKey.REMAINING_GOLD,
                DataTracking.remainingGold.ToString());
            MyFirebaseManager.SetFirebaseProperty(FirebasePropKey.TOTAL_GOLD_EARN,
                DataTracking.totalGoldEarn.ToString());
            MyFirebaseManager.SetFirebaseProperty(FirebasePropKey.REMAINING_GEM, DataTracking.remainingGem.ToString());
            MyFirebaseManager.SetFirebaseProperty(FirebasePropKey.TOTAL_GEM_EARN,
                DataTracking.totalGemEarn.ToString());
            MyFirebaseManager.SetFirebaseProperty(FirebasePropKey.ACCOUNT_LEVEL, DataTracking.accountLevel.ToString());
            MyFirebaseManager.SetFirebaseProperty(FirebasePropKey.HIGHEST_POWER, DataTracking.highestPower.ToString());
            MyFirebaseManager.SetFirebaseProperty(FirebasePropKey.HIGHEST_HP, DataTracking.highestHp.ToString());*/
            MyFirebaseManager.SetFirebaseProperty(FirebasePropKey.DEVICE_ID, SystemInfo.deviceUniqueIdentifier);
#if HAS_APPLOVIN_SDK
            MaxSdk.SetUserId(SystemInfo.deviceUniqueIdentifier);
#endif
            SetPropTrackingIap();
            
        }

        private void BeforeLogEvent(SdkType sdkType)
        {
            if ((sdkType & SdkType.Firebase) > 0)
            {
                SetOnlineTimeFireBase();
            }
        }

        private void Start()
        {
            //StartCoroutine(WaitForAppsFlyerReady());
            StartCoroutine(TrackingOnlineTime());
        }

        public float periodTrackingOnline = 60f;
        private float _lastTimeUpdate;
        private float _totalOnlineTime;

        private IEnumerator TrackingOnlineTime()
        {
            _totalOnlineTime =
                Convert.ToSingle(PlayerPrefs.GetString(PlayerPrefKey.ONLINE_TIME,
                    "0"),CultureInfo.InvariantCulture); //read time from previous session
            _lastTimeUpdate = 0f; //remember this session update time
            float timeWaitToSend = _totalOnlineTime % periodTrackingOnline;
            float timeAdd = timeWaitToSend;
            yield return new WaitForSecondsRealtime(timeAdd);
            while (true)
            {
                SaveOnlineTime();
                // MyFirebaseManager.SetFirebaseProperty("onlineTime",_lastTime.ToString());
                yield return new WaitForSecondsRealtime(periodTrackingOnline);
            }
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus)
            {
                SaveOnlineTime();
            }
        }

        private void SetOnlineTimeFireBase()
        {
            var totalTime = _totalOnlineTime + (Time.realtimeSinceStartup - _lastTimeUpdate);
            // Debug.Log($"Online Time Set Firebase {totalTime}");

            MyFirebaseManager.SetFirebaseProperty(FirebasePropKey.ONLINE_TIME, ((int)totalTime).ToString());
        }

        private void SaveOnlineTime()
        {
            _totalOnlineTime +=
                (Time.realtimeSinceStartup - _lastTimeUpdate); //add time from last update to total online time
            _lastTimeUpdate = Time.realtimeSinceStartup; //memory time update this session
            // Debug.Log($"Online Time Save {_totalOnlineTime} / {_lastTimeUpdate}");
            PlayerPrefs.SetString(PlayerPrefKey.ONLINE_TIME, _totalOnlineTime.ToString(CultureInfo.InvariantCulture));
            PlayerPrefs.Save();
        }

        /*private IEnumerator WaitForAppsFlyerReady()
        {
            yield return new WaitUntil(() => { return AppsFlyer.instance != null; });
            // yield return new WaitForSecondsRealtime(1f);
            StartCoroutine(CheckForFirstOpen());
            MyFirebaseManager.SetFirebaseProperty(FirebasePropKey.APPSFLYER_ID, AppsFlyer.getAppsFlyerId());
        }*/

        

        private void OnEnable()
        {
            /*MMEventManager.AddListener<StartPlayEvent>(this);
            MMEventManager.AddListener<ResultWinEvent>(this);
            MMEventManager.AddListener<ResultLoseEvent>(this);
            MMEventManager.AddListener<FirstWinMapEvent>(this);*/
            MMEventManager.AddListener<AdImpressionGotRewardEvent>(this);
            /*MMEventManager.AddListener<InfoCharacterChanged>(this);
            MMEventManager.AddListener<AccountLevelUpEvent>(this);
            MMEventManager.AddListener<ReRollCardEvent>(this);
            MMEventManager.AddListener<MissionData.MissionCompletedEvent>(this);
            MMEventManager.AddListener<AfterUnlockMapEvent>(this);
            MMEventManager.AddListener<BehaviorInventoryEvent>(this);
            MMEventManager.AddListener<IapPurchaseDoneEvent>(this);
            MMEventManager.AddListener<TrackingCommandSendData>(this);*/
        }

        private void OnDisable()
        {
            /*MMEventManager.RemoveListener<StartPlayEvent>(this);
            MMEventManager.RemoveListener<ResultWinEvent>(this);
            MMEventManager.RemoveListener<ResultLoseEvent>(this);
            MMEventManager.RemoveListener<FirstWinMapEvent>(this);*/
            MMEventManager.RemoveListener<AdImpressionGotRewardEvent>(this);
            /*MMEventManager.RemoveListener<InfoCharacterChanged>(this);
            MMEventManager.RemoveListener<AccountLevelUpEvent>(this);
            MMEventManager.RemoveListener<ReRollCardEvent>(this);
            MMEventManager.RemoveListener<MissionData.MissionCompletedEvent>(this);
            MMEventManager.RemoveListener<AfterUnlockMapEvent>(this);
            MMEventManager.RemoveListener<BehaviorInventoryEvent>(this);
            MMEventManager.RemoveListener<IapPurchaseDoneEvent>(this);
            MMEventManager.RemoveListener<TrackingCommandSendData>(this);*/
        }

        public void LogEvent(string eventName, Dictionary<string, string> dictParam = null,
            SdkType sdkType = SdkType.Firebase)
        {
            // if (dictParam == null)
            // {
            //     Debug.Log($"Event name: {eventName}, Parameters: none");
            // }
            // else
            // {
            //     string parameters = string.Join(", ", dictParam.Select(x => x.Key + ": " + x.Value));
            //     Debug.Log($"Event name: {eventName}, Parameters: {parameters}");
            // }

            EnqueueLogEvent(eventName, dictParam ?? new Dictionary<string, string>(), sdkType);
            // TrackingService.Instance.LogEvent(eventName, dictParam ?? new Dictionary<string, string>(), sdkType);
            // StartCoroutine(IELogEvent(eventName, dictParam, sdkType));
        }

        private Queue<FbEventInfo> _queueLogEvent = new Queue<FbEventInfo>();
        private void EnqueueLogEvent(string eventName, Dictionary<string, string> parameters, SdkType sdkType = SdkType.All)
        {
            _actionQueue.Enqueue(() =>
            {
                TrackingService.Instance.LogEvent(eventName, parameters, sdkType);
            });
            // _queueLogEvent.Enqueue(new FbEventInfo()
            // {
            //     eventName = eventName,
            //     dictValue = parameters,
            //     sdkType = sdkType
            // });
        }

        public void LogEvent_FB(string eventName, Dictionary<string, string> dictParam = null)
        {
            EnqueueLogEvent(eventName, dictParam ?? new Dictionary<string, string>(), SdkType.Firebase);
            // TrackingService.Instance.LogEvent(eventName, dictParam ?? new Dictionary<string, string>(),
            //     SdkType.Firebase);
            // StartCoroutine(IELogEvent(eventName, dictParam, SdkType.Firebase));
        }

        public void LogEvent_AF(string eventName, Dictionary<string, string> dictParam = null)
        {
            
            EnqueueLogEvent(eventName, dictParam ?? new Dictionary<string, string>(), SdkType.AppsFlyer);
            // TrackingService.Instance.LogEvent(eventName, dictParam ?? new Dictionary<string, string>(),
            //     SdkType.AppsFlyer);
            // StartCoroutine(IELogEvent(eventName, dictParam, SdkType.AppsFlyer));
        }

        private IEnumerator IELogEvent(string eventName, Dictionary<string, string> dictParam = null,
            SdkType sdkType = SdkType.All)
        {
            
            TrackingService.Instance.LogEvent(eventName, dictParam ?? new Dictionary<string, string>(), sdkType);
            yield return null;
        }

        public void CollectDataMap(Dictionary<string, string> dictData)
        {
            //dictData.Add(EVENT_PARAM.MAP_ID, GetCurrentMap());
            //dictData.Add(EVENT_PARAM.WAVE_ID, GetCurrentWave());
        }

        private string PREF_KEY_ABI_SHOWED = "Abi_Show";
        private string PREF_KEY_ABI_SELECTED = "Abi_Select";
        

        public List<int> abilityShow;
        public List<int> abilitySelect;

        private bool _isPlaying = false;
        private bool _isFirstLevelUp = false;
        private bool _resumingData = false;

        
        private bool IsStartLogGamePlay()
        {
            return !_resumingData;
        }
        
        /*private string GetCurrentWave()
        {
            return Manager.Instance?.saveData?.waveId.ToString() ?? "";
        }*/

        private void SetPropMaxStage(string data)
        {
            MyFirebaseManager.SetFirebaseProperty(FirebasePropKey.MAX_STAGE, data);
        }

        private int _totalAdsViewSuccess = -1;

        public int TotalAdsView
        {
            get
            {
                if (_totalAdsViewSuccess == -1)
                {
                    _totalAdsViewSuccess = PlayerPrefs.GetInt(PlayerPrefKey.TOTAL_ADS_VIEW, 0);
                }

                return _totalAdsViewSuccess;
            }
            set { _totalAdsViewSuccess = value; }
        }

        private string _totalAdsRevenue = string.Empty;

        public string TotalAdsRevenue
        {
            get
            {
                if (string.Empty.Equals(_totalAdsRevenue))
                {
                    _totalAdsRevenue = PlayerPrefs.GetString(PlayerPrefKey.TOTAL_ADS_REVENUE, "0");
                }

                return _totalAdsRevenue;
            }
            set { _totalAdsRevenue = value; }
        }

        public void OnMMEvent(AdImpressionGotRewardEvent eventType)
        {
            //var info = eventType.adInfo;
            TotalAdsView++;
            //double totalRevenue = info.Revenue + Convert.ToDouble(TotalAdsRevenue,CultureInfo.InvariantCulture);
            //TotalAdsRevenue = totalRevenue.ToString(CultureInfo.InvariantCulture);
            PlayerPrefs.SetInt(PlayerPrefKey.TOTAL_ADS_VIEW, TotalAdsView);
            PlayerPrefs.SetString(PlayerPrefKey.TOTAL_ADS_REVENUE, TotalAdsRevenue);
            PlayerPrefs.Save();
            // Debug.Log($"Revenue {TotalAdsRevenue}");
            MyFirebaseManager.SetFirebaseProperty(FirebasePropKey.IAA_COUNT, TotalAdsView.ToString());
            //MyFirebaseManager.SetFirebaseProperty(FirebasePropKey.IAA_REVENUE, TotalAdsRevenue);
#if HAS_APPSFLYER_SDK
            //send appflyer
            Dictionary<string, string> dictionary = new Dictionary<string, string>()
            {
                { AppsFlyerParameter.AF_ADPLATFORM, eventType.platform },
                { AppsFlyerParameter.AF_ADSOURCE, info.NetworkName },
                { AppsFlyerParameter.AF_ADUNIT_NAME, info.AdUnitIdentifier },
                { AppsFlyerParameter.AF_ADFORMAT, info.AdFormat },
                { AppsFlyerParameter.AF_VALUE, info.Revenue.ToString(CultureInfo.InvariantCulture) },
                { AppsFlyerParameter.AF_CURRENCY, "USD" },
                { EVENT_PARAM.ADS_LOCATION, GameGlobalManager.RewardAdsPos },
                { EVENT_PARAM.MAP_ID, GetCurrentMap() },
                //{ EVENT_PARAM.WAVE_ID, GetCurrentWave() },
            };
            LogEvent(
                "af_ad_complete",
                dictionary,
                SdkType.AppsFlyer
            );
#endif
        }

        private void SetPropTrackingIap()
        {
            /*MyFirebaseManager.SetFirebaseProperty(FirebasePropKey.IAP_COUNT, DataTracking.iapCount.ToString());
            MyFirebaseManager.SetFirebaseProperty(FirebasePropKey.IAP_CURRENCY, DataTracking.iapCurrency);
            MyFirebaseManager.SetFirebaseProperty(FirebasePropKey.IAP_REVENUE,
                DataPlayer.iapTracking.GetTotalRevenue(DataTracking.iapCurrency));*/
        }

        private bool delaySaveIapTracking;

        private IEnumerator DelaySaveIapTracking()
        {
            yield return new WaitForFixedUpdate();
            //DataPlayer.SaveIapTracking();
            delaySaveIapTracking = false;
        }


        private Queue<FbPropInfo> _propInfoQueue = new Queue<FbPropInfo>();
        public void EnqueueSetProp(string s, string value)
        {
            
#if HAS_FIREBASE_SDK
            // _propInfoQueue.Enqueue(new FbPropInfo(){key = s, value = value});
            _actionQueue.Enqueue(() =>
            {
                FirebaseAnalytics.SetUserProperty(s,value);
            });
#endif
        }
    }

    [Serializable]
    public struct TrackingCommandSendData
    {
        public string eventName;
        public Dictionary<string, string> dictParam;
    }


    [Serializable]
    public class AbilitySelectInfo
    {
        public int id;
        public int level;
        public bool isPassive;
    }

    [Serializable]
    public class ItemsAndCategory
    {
        public string category;
        public List<BaseItem> items;
        public HashSet<BaseItem> itemsSet;

        public void BuildItemsSet()
        {
            if (itemsSet == null)
            {
                itemsSet = new HashSet<BaseItem>();
            }

            itemsSet.Clear();
            foreach (var i in items)
            {
                itemsSet.Add(i);
            }
        }

        public bool ContainsItem(BaseItem item)
        {
            return itemsSet.Contains(item);
        }
    }


    [Serializable]
    public class FbPropInfo
    {
        public string key;
        public string value;
    }
    
    [Serializable]
    public class FbEventInfo
    {
        public string eventName;
        public Dictionary<string,string> dictValue;
        public SdkType sdkType;
    }
}