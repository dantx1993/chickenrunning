using System.Collections.Generic;

using TheArchitect.Extensions;

namespace TheArchitect.Unity.Network.Http
{
    public class HttpResult
    {
        public string error;
        public int statusCode;
        public string origin;
        public Dictionary<string, string> responseHeader;

        public T OriginObject<T>() => origin.JsonToObjectTA<T>();

        public HttpResult(
          string _origin,
          string _error,
          int _statusCode,
          Dictionary<string, string> _headers)
        {
            origin = _origin;
            error = _error;
            statusCode = _statusCode;
            responseHeader = _headers;
        }
    }
}
