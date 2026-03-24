#if HAS_FACEBOOK_SDK
using Facebook.Unity;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using Logger = SdkService.Components.Log.Logger;

namespace SdkService.Components.Authentication
{
    public class FacebookAuth : IAuthenticationProvider
    {
        public void Initialize()
        {
            if (!FB.IsInitialized)
            {
                FB.Init(InitCallback, OnHideUnity);
            }
            else
            {
                FB.ActivateApp();
            }
        }

        private void InitCallback()
        {
            if (FB.IsInitialized)
            {
                // Signal an app activation App Event
                FB.ActivateApp();
                // Continue with Facebook SDK
                // ...
            }
            else
            {
                Logger.Log(GetType().Name, "Failed to Initialize the Facebook SDK");
            }
        }

        private void OnHideUnity(bool isGameShown)
        {
            if (!isGameShown)
            {
                // Pause the game - we will need to hide
                Time.timeScale = 0;
            }
            else
            {
                // Resume the game - we're getting focus again
                Time.timeScale = 1;
            }
        }

        AuthenticateResult authenResult;

        public async Task<AuthenticateResult> SignIn()
        {
            var permissions = new List<string>() { "public_profile", "email", "user_friends" };
            FB.LogInWithReadPermissions(permissions, OnSigninCallback);
            return authenResult;
        }

        private void OnSigninCallback(ILoginResult result)
        {
            if (FB.IsLoggedIn)
            {
                var token = result.AccessToken.TokenString;
                authenResult = new AuthenticateResult(true, token);
            }
            else
            {
                Logger.Log(GetType().Name, "User cancelled login");
                authenResult = new AuthenticateResult(false, null);
            }
        }

        public void SignOut()
        {
            FB.LogOut();
        }
    }
}
#endif