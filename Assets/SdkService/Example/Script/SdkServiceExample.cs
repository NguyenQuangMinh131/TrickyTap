using SdkService.Components.Ads;
using SdkService.Components.Tracking;
using SdkService.Components.Authentication;
using UnityEngine;
using UnityEngine.UI;

public class SdkServiceExample : MonoBehaviour
{
    [SerializeField]
    private Button buttonShowInters;
    [SerializeField]
    private Button buttonShowReward;
    [SerializeField]
    private Button buttonShowBanner;
    [SerializeField]
    private Button buttonHideBanner;

    [SerializeField]
    private Button loginGoogle;

    [SerializeField]
    private Button loginFacebook;

    [SerializeField]
    public Text textMessage;

    private void Awake()
    {
        AdsService.Instance.Init();
        TrackingService.Instance.Init();
        AuthenticationService.Instance.Init();

        buttonShowInters.onClick.AddListener(ShowInterstitial);

        buttonShowReward.onClick.AddListener(ShowReward);

        buttonShowBanner.onClick.AddListener(ShowBanner);

        buttonHideBanner.onClick.AddListener(HideBanner);

        loginGoogle.onClick.AddListener(LoginGoogle);

        loginFacebook.onClick.AddListener(LoginFacebook);
    }

    private void ShowInterstitial()
    {
        AdsService.Instance.ShowInterstitial("Example", () =>
        {
            //Handle when ads close (Optional)
        });
    }

    private void ShowReward()
    {
        AdsService.Instance.ShowRewardVideo("Example", "Button_ShowReward", (result) =>
        {
            //Handle rewarded
        });
    }

    private void ShowBanner()
    {
        AdsService.Instance.ShowBanner();
    }

    private void HideBanner()
    {
        AdsService.Instance.HideBanner();
    }

    private async void LoginGoogle()
    {
        var token = await AuthenticationService.Instance.SignIn(SdkService.Runtime.SdkType.Google);
        textMessage.text = $"Google sigin token: " + token;
    }

    private async void LoginFacebook()
    {
        var token = await AuthenticationService.Instance.SignIn(SdkService.Runtime.SdkType.Facebook);
        textMessage.text = $"Facebook sigin token: " + token;
    }
}