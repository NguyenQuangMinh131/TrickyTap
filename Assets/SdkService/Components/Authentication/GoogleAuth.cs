#if HAS_GOOGLE_SDK
using Google;
using SdkService.Components.Log;
using SdkService.Runtime;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SdkService.Components.Authentication
{
    public class GoogleAuth : IAuthenticationProvider
    {
        private GoogleSignInConfiguration configuration;

        public void Initialize()
        {
            configuration = new GoogleSignInConfiguration
            {
                WebClientId = SdkSetting.RuntimeAsset.GoogleSetting.ClientID,
                RequestIdToken = true
            };
        }

        public async Task<AuthenticateResult> SignIn()
        {
            GoogleSignIn.Configuration = configuration;
            GoogleSignIn.Configuration.UseGameSignIn = false;
            GoogleSignIn.Configuration.RequestIdToken = true;
            Logger.Log(GetType().Name, "Calling SignIn");

            var task = GoogleSignIn.DefaultInstance.SignIn();

            while (!task.IsCompleted)
            {
                await Task.Yield();
            }

            if (task.Exception != null)
            {
                Logger.LogError(GetType().Name, $"Google Sign-In failed: {task.Exception}");
                return new AuthenticateResult(false, null);
            }
            else if (task.Result != null)
            {
                Logger.Log(GetType().Name, $"Google Sign-In successful. ID Token: {task.Result.IdToken}");
                return new AuthenticateResult(true, task.Result.IdToken);
            }
            else
            {
                Logger.LogError(GetType().Name, $"Google Sign-In result is null");
                return new AuthenticateResult(false, null);
            }
        }

        public void SignOut()
        {
            Logger.Log(GetType().Name, "Calling SignOut");
            GoogleSignIn.DefaultInstance.SignOut();
        }
    }
}
#endif