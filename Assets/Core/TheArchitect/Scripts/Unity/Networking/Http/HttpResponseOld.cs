using System.Net;
using System.Net.Http;

namespace TheArchitect.Unity.Network.Http
{
    public class HttpResponseOld
    {
        public HttpResponseMessage Origin { get; private set; }

        public HttpStatusCode StatusCode { get; private set; }

        public string Reason { get; private set; }

        public string Result { get; private set; }

        public bool IsSuccess { get; private set; }

        public HttpResponseOld(HttpResponseMessage httpResponse)
        {
            this.Origin = httpResponse;
            this.StatusCode = httpResponse.StatusCode;
            this.Reason = httpResponse.ReasonPhrase;
            this.Result = httpResponse.Content.ReadAsStringAsync().GetAwaiter().GetResult();
            this.IsSuccess = httpResponse.IsSuccessStatusCode;
        }
    }
}