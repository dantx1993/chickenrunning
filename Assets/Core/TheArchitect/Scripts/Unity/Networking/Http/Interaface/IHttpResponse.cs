using System.Collections.Generic;

namespace TheArchitect.Unity.Network.Http
{
    public interface IHttpResponse
    {
        int Status { get; set; }

        string Error { get; set; }

        object Data { get; set; }

        string Content { get; set; }

        Dictionary<string, string> Headers { get; set; }

        HttpResult GetError();

        IHttpRequest Origin { get; set; }
    }
}