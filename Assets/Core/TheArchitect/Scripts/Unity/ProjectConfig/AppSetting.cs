using System;
using System.Collections.Generic;

using TheArchitect.Unity.Network;
using TheArchitect.Unity.Purchasing;

using UnityEngine;

namespace TheArchitect.Unity
{
    [ExecuteInEditMode]
    [CreateAssetMenu(fileName = "ProjectSetting", menuName = "TheArchitect/Create ProjectSetting", order = 1)]
    public class AppSetting : ScriptableObject
    {
        [Space, Header("DISTRIBUTOR")]
        [SerializeField] private int _selectedDistributeIndex = 0;
        [SerializeField] private List<Distributor> _distributors = new List<Distributor>() { new Distributor("Development") };
        [Space, Header("DEBUG")]
        [SerializeField] private bool _enableVerboseLog = true;
        [SerializeField] private bool _enableLogViewer = true;

        private static AppSetting _instance;
        
        public static AppSetting Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = Resources.Load<AppSetting>("ProjectSetting");
                    if (_instance == null)
                        _instance = CreateInstance<AppSetting>();
                }
                return _instance;
            }
        }

        public Distributor Selection => _distributors[_selectedDistributeIndex];

        public List<Distributor> Distributors
        {
            get => _distributors;
            internal set => _distributors = value;
        }

        public int SelectedDistributeIndex
        {
            get => _selectedDistributeIndex;
            set => _selectedDistributeIndex = value;
        }

        public void Load()
        {
        }

        public static string HttpUrl => Instance.Selection.urlWeb;

        public static Protocols WebProtocol => (Protocols)Instance.Selection.webPrototol;

        public static int HttPort => Instance.Selection.portWeb;

        public static string SocketUrl => Instance.Selection.urlSocket;

        public static Protocols SocketProtocol => (Protocols)Instance.Selection.socketPrototol;

        public static int SocketPort => Instance.Selection.portSocket;

        public static Protocols LogProtocol => (Protocols)Instance.Selection.logPrototol;

        public static string EnvironmentName => Instance.Selection.name;

        public static bool EnableLogViewer
        {
            get => Instance._enableLogViewer;
            set => Instance._enableLogViewer = value;
        }

        public static bool EnableVerboseLog
        {
            get => Instance._enableVerboseLog;
            set => Instance._enableVerboseLog = value;
        }

        public static T GetExtraInfo<T>(string key) => ContainsExtraInfo(key) ? (T)Convert.ChangeType(Instance.Selection.extraInfo.Find(p => p.key == key).value, typeof(T)) : default(T);

        public static bool ContainsExtraInfo(string key) => Instance.Selection.extraInfo.Contains(Instance.Selection.extraInfo.Find(p => p.key == key));

        [Serializable]
        public class Distributor
        {
            public string name;
            public string urlWeb = "127.0.0.1";
            public Protocols webPrototol = Protocols.HTTP;
            public int portWeb = 80;
            public string urlSocket = "127.0.0.1";
            public Protocols socketPrototol = Protocols.TCP;
            public int portSocket = 4530;
            public string urlLog = "127.0.0.1";
            public Protocols logPrototol = Protocols.UDP;
            public int portLog = 25514;
            public string bundleIdentifier = "com.thearchitect.game.sample";
            public List<DistributorPlatform> platforms;
            public List<ExtraInfo> extraInfo = new List<ExtraInfo>();
            public List<PurchaserProduct> purchases = new List<PurchaserProduct>();

            public Distributor(string name)
            {
                this.name = name;
                this.platforms = new List<DistributorPlatform>()
                {
                    new DistributorPlatform((RuntimePlatform) 7),
                    new DistributorPlatform((RuntimePlatform) 11),
                    new DistributorPlatform((RuntimePlatform) 8)
                };
            }

            public Distributor(string name, AppSetting.Distributor clone)
            {
                this.name = name;
                this.urlWeb = clone.urlWeb;
                this.webPrototol = clone.webPrototol;
                this.portWeb = clone.portWeb;
                this.urlSocket = clone.urlSocket;
                this.socketPrototol = clone.socketPrototol;
                this.portSocket = clone.portSocket;
                this.urlLog = clone.urlLog;
                this.logPrototol = clone.logPrototol;
                this.portLog = clone.portLog;
                this.bundleIdentifier = clone.bundleIdentifier;
                this.platforms = new List<DistributorPlatform>(clone.platforms);
                this.extraInfo = new List<ExtraInfo>(clone.extraInfo);
                this.purchases = new List<PurchaserProduct>(clone.purchases);
            }

            public DistributorPlatform GetPlatform(RuntimePlatform platform)
            {
                DistributorPlatform platform1 = this.platforms.Find(p => p.type == platform);
                if (platform1 == null)
                {
                    platform1 = new DistributorPlatform(platform)
                    {
                        versions = this.platforms[0].versions
                    };
                }
                return platform1;
            }
        }

        [Serializable]
        public class DistributorPlatform
        {
            public RuntimePlatform type;
            public int[] versions = new int[4] { 0, 1, 0, 1 };

            public DistributorPlatform(RuntimePlatform type) => this.type = type;

            public int MajorVersion
            {
                get => versions[0];
                set => versions[0] = value;
            }

            public int MinorVersion
            {
                get => versions[1];
                set => versions[1] = value;
            }

            public int PatchVersion
            {
                get => versions[2];
                set => versions[2] = value;
            }

            public int BuildVersion
            {
                get => versions[3];
                set => versions[3] = value;
            }

            public string Version => string.Format("{0}.{1}.{2}", this.MajorVersion, this.MinorVersion, this.PatchVersion);

            public string FullVersion => string.Format("{0}.{1}", this.Version, this.BuildVersion);

            public void SetVersion(string version, string subVersion)
            {
                string[] strArray = version.Split(".".ToCharArray());
                if ((uint)strArray.Length > 0U)
                {
                    int index = 0;
                    foreach (string s in strArray)
                    {
                        int result = 0;
                        if (int.TryParse(s, out result))
                        {
                            this.versions[index] = result;
                            ++index;
                            if (index >= 3)
                                break;
                        }
                    }
                }
                int result1 = 0;
                if (!int.TryParse(subVersion, out result1))
                    return;
                this.BuildVersion = result1;
            }
        }

        [Serializable]
        public class ExtraInfo
        {
            public string key;
            public string value;
        }
    }
}
