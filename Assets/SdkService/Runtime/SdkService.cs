using System.Linq;

namespace SdkService.Runtime
{
    public class SdkService
    {
        public static SdkCollection GetRuntimeSdkInfos()
        {
            SdkInfoRuntime runtimeSdkInfo = SdkInfoRuntime.RuntimeInfo;
            return runtimeSdkInfo != null ? runtimeSdkInfo.Sdks : null;
        }

        public static bool CanDefineScriptingSymbols()
        {
            SdkInfoRuntime runtimeSdkInfo = SdkInfoRuntime.RuntimeInfo;
            return runtimeSdkInfo != null && runtimeSdkInfo.defineScriptingSymbols;
        }

        public static void SetDefineScriptingSymbols(bool shouldDefine)
        {
            SdkInfoRuntime runtimeSdkInfo = SdkInfoRuntime.RuntimeInfo;
            if (runtimeSdkInfo != null)
            {
                runtimeSdkInfo.defineScriptingSymbols = shouldDefine;
            }
        }
    }
}