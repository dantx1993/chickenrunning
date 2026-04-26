
using TheArchitect.Unity.Network;
using System;
using UnityEngine;
using TheArchitect.Common.Injection;

namespace TheArchitect.Unity
{
    internal class DefaultSetting : ITheArchitechClientSettings
    {
        private bool _isDebug;
        private IServerMode _serverConfigHttp = (IServerMode)null;
        private IServerMode _serverConfigSocket;
        private int[] _rect = null;

        public bool IsDebug
        {
            get => _isDebug;
            set => _isDebug = value;
        }

        public EPlatform Platform
        {
            get
            {
                switch ((int)Application.platform)
                {
                    case 0:
                    case 7:
                    case 16:
                        return EPlatform.Editor;
                    case 1:
                    case 2:
                    case 13:
                        return EPlatform.Standalone;
                    case 8:
                        return EPlatform.iOS;
                    case 11:
                        return EPlatform.Android;
                    case 17:
                        return EPlatform.WebGL;
                    case 18:
                    case 19:
                    case 20:
                        return EPlatform.WindowPhone;
                    default:
                        return EPlatform.Editor;
                }
            }
        }

        public IServerMode ServerModeHttp
        {
            get => _serverConfigHttp ?? throw new NotImplementedException("Server Http not yet Init. Please setup before use. Thanks!");
            set => _serverConfigHttp = value;
        }

        public IServerMode ServerModeSocket
        {
            get => _serverConfigSocket ?? throw new NotImplementedException("Server Socket not yet Init. Please setup before use. Thanks!");
            set => _serverConfigSocket = value;
        }

        public string UniqueDeviceIdentification => SystemInfo.deviceUniqueIdentifier;

        public string CachePath => TheArchitectInjection.Configuration.CachePath;

        public ENetworkDataType NetworkDataState => Application.internetReachability == NetworkReachability.NotReachable ? ENetworkDataType.None : (Application.internetReachability == NetworkReachability.ReachableViaLocalAreaNetwork ? ENetworkDataType.LocalArea : (Application.internetReachability == NetworkReachability.ReachableViaCarrierDataNetwork ? ENetworkDataType.MobileData : ENetworkDataType.Unknown));

        public int[] RectScreen
        {
            get
            {
                _rect ??= new int[4]
                {
                    0,
                    0,
                    Screen.width,
                    Screen.height
                };
                return _rect;
            }
            set => _rect = value;
        }

        public DefaultSetting(IServerMode socketMode, IServerMode httpMode)
        {
            _serverConfigSocket = socketMode;
            _serverConfigHttp = httpMode;
            Init();
        }

        public void Init()
        {
        }
    }
}
