using System.Collections.Generic;

namespace TheArchitect.Unity.Network.Http
{
    public class HttpResponse : IHttpResponse
    {
        public object Data { get; set; }

        public string Error { get; set; }

        public string Content { get; set; }

        public int Status { get; set; }

        public IHttpRequest Origin { get; set; }

        public Dictionary<string, string> Headers { get; set; }

        public HttpResult GetError() => new HttpResult(Content, Error, Status, Headers);

        public HttpResponse(
          IHttpRequest origin,
          string text,
          string error,
          object data,
          Dictionary<string, string> headers)
        {
            Origin = origin;
            Content = text;
            Error = error;
            Data = data;
            Headers = headers;
        }
    }
}
