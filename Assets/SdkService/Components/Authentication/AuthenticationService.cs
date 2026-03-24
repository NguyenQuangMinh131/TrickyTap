using SdkService.Runtime;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Logger = SdkService.Components.Log.Logger;

namespace SdkService.Components.Authentication
{
    public class AuthenticateResult
    {
        public bool Success { get; }
        public string IdToken { get; }

        public AuthenticateResult(bool success, string idToken)
        {
            this.Success = success;
            this.IdToken = idToken;
        }
    }

    public class AuthenticationService : SingletonMonoDontDestroy<AuthenticationService>
    {
        private Dictionary<SdkType, IAuthenticationProvider> providers = new Dictionary<SdkType, IAuthenticationProvider>();

        public void Init()
        {
#if HAS_FACEBOOK_SDK
            FacebookAuth facebook = new FacebookAuth();
            facebook.Initialize();
            providers.Add(SdkType.Facebook, facebook);
#endif

#if HAS_GOOGLE_SDK
            GoogleAuth google = new GoogleAuth();
            google.Initialize();
            providers.Add(SdkType.Google, google);
#endif
        }

        public async Task<AuthenticateResult> SignIn(SdkType type)
        {
            if (!providers.ContainsKey(type))
            {
                Logger.LogWarning(GetType().Name, $"No {type} SDK install yet!");
                return null;
            }
            return await providers[type].SignIn();
        }

        public void SignOut(SdkType type)
        {
            if (!providers.ContainsKey(type))
            {
                Logger.LogWarning(GetType().Name, $"No {type} SDK install yet!");
                return;
            }
            providers[type].SignOut();
        }
    }
}