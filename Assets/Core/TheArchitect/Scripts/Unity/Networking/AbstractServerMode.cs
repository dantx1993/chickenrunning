using System.Collections.Generic;

namespace TheArchitect.Unity.Network
{
    public abstract class AbstractServerMode : IServerMode
    {
        protected Protocols _protocol;
        protected string _domain;
        protected int _port;
        protected Dictionary<string, object> _extraInfo;

        protected AbstractServerMode(string domain, int port, Protocols protocol)
        {
            _port = port;
            _domain = string.IsNullOrEmpty(domain) ? "127.0.0.1" : domain;
            _protocol = protocol;
        }

        public virtual string Domain => _domain;

        public virtual int Port => _port;

        public virtual Protocols Protocol => _protocol;

        public virtual string GetBaseUrl() => string.Format("{0}:{1}", _domain, Port);

        public virtual string GetBaseUrl(string api) => string.Format("{0}/{1}", GetBaseUrl(), api);

        public virtual object GetExtraInfo(string key) => _extraInfo.ContainsKey(key) ? _extraInfo[key] : null;
    }
}
