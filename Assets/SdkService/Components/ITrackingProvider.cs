using SdkService.Runtime;
using System.Collections.Generic;

namespace SdkService.Components
{
    public interface ITrackingProvider
    {
        public void Initialize();

        public void LogEvent(string eventName, Dictionary<string, string> parameters);
    }
}