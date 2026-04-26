using System.Collections.Generic;

using TheArchitect.Unity.Network;
using TheArchitect.Unity.Network.Http;

namespace TheArchitect.Unity
{
    internal class AppConfig
    {
        private ITheArchitechClientSettings _setting;

        public AppConfig() => InitSetting();

        internal void InitSetting()
        {
            string zoneName = AppSetting.GetExtraInfo<string>("ZoneName");
            if (string.IsNullOrEmpty(zoneName))
                zoneName = AppSetting.EnvironmentName;
            _setting = new DefaultSetting((IServerMode)new SocketServerMode(AppSetting.SocketUrl, AppSetting.SocketPort, AppSetting.SocketProtocol, zoneName), (IServerMode)new HttpServerMode(AppSetting.HttpUrl, AppSetting.HttPort, AppSetting.WebProtocol));
        }

        public void ChangeDistribute(int index)
        {
            AppSetting.Instance.SelectedDistributeIndex = index;
            InitSetting();
            HttpHandler.Instance.LoadConfig(_setting.ServerModeHttp);
        }

        public ITheArchitechClientSettings Setting => _setting;

        private class SocketServerMode : AbstractServerMode
        {
            public SocketServerMode(string domain, int port, Protocols protocol, string zoneName)
              : base(domain, port, protocol)
            {
                _extraInfo = new Dictionary<string, object>
                {
                    { "ZoneName", zoneName }
                };
            }
        }

        private class HttpServerMode : AbstractServerMode
        {
            public HttpServerMode(string domain, int port, Protocols protocol)
              : base(domain, port, protocol)
            {
            }

            public override string GetBaseUrl() => _protocol == Protocols.HTTP && Port == 80 || _protocol == Protocols.HTTPS && Port == 443 ? string.Format("{0}://{1}", _protocol.ToString().ToLower(), _domain) : string.Format("{0}://{1}:{2}", _protocol.ToString().ToLower(), _domain, Port);
        }
    }
}
