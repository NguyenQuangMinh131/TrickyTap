using System;
using System.Collections;
using UnityEngine;

namespace SdkService.Runtime
{
    public enum SdkType
    {
        All = 1,
        Adjust = 2,
        Firebase = 4,
        AppsFlyer = 8,
        Applovin = 16,
        IronSource = 32,
        Facebook = 64,
        Google = 128,
        AppleCenter = 256,
    }

    [Serializable]
    public class SdkInfo
    {
        [SerializeField] public int ID;
        [SerializeField] public string Name;
        [SerializeField] public bool IsInstalled;
        [SerializeField] public string InstalledVersion;
        [SerializeField] public string AssetPath;
        [SerializeField] public string[] DependencyDirectories;
        [SerializeField] public string[] DependencyFiles;
    }

    [Serializable]
    public class SdkCollection : IEnumerable
    {
        [SerializeField] public SdkInfo[] Sdks;

        public SdkInfo this[int index]
        {
            get => Sdks[index];
            set => Sdks[index] = value;
        }

        public IEnumerator GetEnumerator()
        {
            return Sdks.GetEnumerator();
        }

        public SdkCollection(int length)
        {
            Sdks = new SdkInfo[length];
        }

        public int Length => Sdks.Length;
    }
}