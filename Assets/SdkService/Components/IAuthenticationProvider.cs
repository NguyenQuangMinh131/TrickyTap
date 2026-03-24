using SdkService.Components.Authentication;
using System.Threading.Tasks;

namespace SdkService.Components
{
    public interface IAuthenticationProvider
    {
        public void Initialize();

        public Task<AuthenticateResult> SignIn();

        public void SignOut();
    }
}