using UnityEngine;
using GoogleMobileAds.Api; 
using GoogleMobileAds.Common;
using Firebase.Analytics; 
using System;

public class AdManager : MonoBehaviour
{
    public static AdManager Instance;

    [Header("---- DÙNG ID TEST NÀY ĐỂ CHẠY THỬ ----")]
    // Banner Test
    [SerializeField] private string bannerId = "ca-app-pub-3940256099942544/6300978111"; 
    
    // MREC Test (Dùng chung ID với banner cũng được)
    [SerializeField] private string mrecId = "ca-app-pub-3940256099942544/6300978111"; 
    
    // Interstitial Test (Chuyển màn)
    [SerializeField] private string interstitialId = "ca-app-pub-3940256099942544/1033173712"; 
    
    // Rewarded Test (Xem nhận quà)
    [SerializeField] private string rewardedId = "ca-app-pub-3940256099942544/5224354917"; 
    
    // App Open Test (Mở game)
    [SerializeField] private string appOpenId = "ca-app-pub-3940256099942544/9257395921"; 

    private const string NO_ADS_KEY = "REMOVE_ADS_PURCHASED"; // Key lưu trạng thái mua

    private BannerView bannerView;
    private BannerView mrecView; 
    private InterstitialAd interstitialAd;
    private RewardedAd rewardedAd;
    private AppOpenAd appOpenAd;
    private DateTime expireTime;

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        MobileAds.Initialize(initStatus => {
            // Chỉ load quảng cáo nếu chưa mua No Ads
            if (!IsNoAds()) 
            {
                LoadBanner();
                LoadMrec(); 
                LoadInterstitial();
                LoadAppOpenAd();
            }
            // Rewarded thì luôn load (để người chơi xem nhận quà chủ động)
            LoadRewarded();
        });
        
        AppStateEventNotifier.AppStateChanged += OnAppStateChanged;
    }

    // --- 🔽 HÀM CHECK & MUA NO ADS ---
    public bool IsNoAds()
    {
        return PlayerPrefs.GetInt(NO_ADS_KEY, 0) == 1;
    }

    public void BuyNoAds()
    {
        // 1. Lưu trạng thái đã mua
        PlayerPrefs.SetInt(NO_ADS_KEY, 1);
        PlayerPrefs.Save();

        // 2. Xóa hết quảng cáo đang hiện
        if (bannerView != null) bannerView.Destroy();
        if (mrecView != null) mrecView.Destroy();
        if (interstitialAd != null) interstitialAd.Destroy();
        if (appOpenAd != null) appOpenAd.Destroy();
        
        Debug.Log("Đã kích hoạt chế độ NO ADS!");
    }
    // ---------------------------------

    public void LoadBanner()
    {
        if (IsNoAds()) return; // Đã mua thì không load
        if (bannerView != null) bannerView.Destroy();
        bannerView = new BannerView(bannerId, AdSize.Banner, AdPosition.Bottom);
        bannerView.LoadAd(new AdRequest());
    }

    public void LoadMrec()
    {
        if (IsNoAds()) return; // Đã mua thì không load
        if (mrecView != null) mrecView.Destroy();
        mrecView = new BannerView(mrecId, AdSize.MediumRectangle, AdPosition.Center); 
    }
    public void ShowMrec() { if (mrecView == null && !IsNoAds()) LoadMrec(); mrecView?.LoadAd(new AdRequest()); }
    public void HideMrec() { if (mrecView != null) mrecView.Destroy(); }

    public void LoadInterstitial()
    {
        if (IsNoAds()) return; // Đã mua thì không load
        if (interstitialAd != null) { interstitialAd.Destroy(); interstitialAd = null; }
        InterstitialAd.Load(interstitialId, new AdRequest(), (InterstitialAd ad, LoadAdError error) => {
            if (error != null || ad == null) return;
            interstitialAd = ad;
            interstitialAd.OnAdFullScreenContentClosed += () => LoadInterstitial(); 
        });
    }

    public void TryShowInterstitial(Action onAdClosed = null, int currentLevel = 0)
    {
        if (IsNoAds()) // Nếu mua rồi -> Bỏ qua quảng cáo, chơi tiếp luôn
        {
            onAdClosed?.Invoke();
            return;
        }
        
        // (Logic check level cũ của bạn để ở đây nếu muốn)
        ShowInterstitial(onAdClosed);
    }

    private void ShowInterstitial(Action onAdClosed)
    {
        if (interstitialAd != null && interstitialAd.CanShowAd()) {
            interstitialAd.OnAdFullScreenContentClosed += () => {
                onAdClosed?.Invoke();
                LoadInterstitial(); 
            };
            interstitialAd.Show();
        } else {
            onAdClosed?.Invoke();
        }
    }

    public void LoadRewarded()
    {
        // Rewarded luôn load để người chơi nhận quà
        if (rewardedAd != null) { rewardedAd.Destroy(); rewardedAd = null; }
        RewardedAd.Load(rewardedId, new AdRequest(), (RewardedAd ad, LoadAdError error) => {
            if (error != null || ad == null) return;
            rewardedAd = ad;
            rewardedAd.OnAdFullScreenContentClosed += () => LoadRewarded();
        });
    }

    public void ShowRewarded(Action onSuccess)
    {
        if (rewardedAd != null && rewardedAd.CanShowAd()) {
            rewardedAd.Show((Reward reward) => {
                FirebaseAnalytics.LogEvent("ad_rewarded_complete");
                onSuccess?.Invoke(); 
            });
        }
    }

    public void LoadAppOpenAd()
    {
        if (IsNoAds()) return;
        if (appOpenAd != null) { appOpenAd.Destroy(); appOpenAd = null; }
        AppOpenAd.Load(appOpenId, new AdRequest(), (AppOpenAd ad, LoadAdError error) => {
            if (error != null || ad == null) return;
            appOpenAd = ad;
            expireTime = DateTime.Now + TimeSpan.FromHours(4); 
        });
    }

    public void ShowAppOpenAdIfAvailable()
    {
        if (IsNoAds()) return;
        if (appOpenAd != null && appOpenAd.CanShowAd() && DateTime.Now < expireTime) {
            appOpenAd.Show();
            appOpenAd.OnAdFullScreenContentClosed += () => LoadAppOpenAd();
        } else {
            LoadAppOpenAd();
        }
    }

    private void OnAppStateChanged(AppState state)
    {
        if (state == AppState.Foreground) ShowAppOpenAdIfAvailable();
    }
    // ---------------------------------------------------------
    // 🔽 THÊM ĐOẠN NÀY ĐỂ TEST TRONG EDITOR
    // ---------------------------------------------------------
    
    // Cho phép bấm chuột phải vào AdManager -> Chọn "Reset No Ads"
    [ContextMenu("👉 RESET NO ADS (Bật lại quảng cáo)")]
    public void ResetNoAds()
    {
        // Xóa key đã mua
        PlayerPrefs.DeleteKey(NO_ADS_KEY);
        PlayerPrefs.Save();
        
        Debug.Log("✅ Đã Reset! Quảng cáo sẽ hiện lại vào lần chơi sau.");
    }
}
