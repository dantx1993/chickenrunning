using System;
using System.Collections;

namespace TheArchitect.Unity.Network.Http
{
    public class HttpRequest : IHttpRequest
    {
        public HttpMethod Method { set; get; }

        public Action<int> OnProgress { set; get; }

        public Action<IHttpResponse> OnResponse { set; get; }

        public IDictionary RequestData { set; get; }

        public IDictionary Headers { get; set; }

        public int TimeOut { set; get; }

        public string Path { get; set; }

        public string CustomUrl { get; set; }

        public string CustomAuth { get; set; }

        public string PublicKey { get; set; }

        public HttpEncoding Encoding { get; set; }

        public bool IsEnableLog { get; set; }

        public int RedirectLimit { get; set; }

        public int RetryTime { get; set; }

        public Func<IHttpResponse, bool> WithRetry { get; set; }

        public DateTime CreatedAt { get; }

        public HttpRequest(string api)
        {
            Path = api;
            IsEnableLog = true;
            TimeOut = 120;
            CreatedAt = DateTime.Now;
        }

        public IHttpRequest SetCustomUrl(string url)
        {
            CustomUrl = url;
            return (IHttpRequest)this;
        }

        public IHttpRequest SetEncoding(HttpEncoding encoding)
        {
            Encoding = encoding;
            return (IHttpRequest)this;
        }

        public IHttpRequest SetProgress(Action<int> onProgress)
        {
            OnProgress = onProgress;
            return this;
        }

        public IHttpRequest SetMethod(HttpMethod method)
        {
            Method = method;
            return this;
        }

        public IHttpRequest SetTimeout(int timeout)
        {
            TimeOut = timeout;
            return this;
        }

        public IHttpRequest SetPublicKey(string publicKey)
        {
            PublicKey = publicKey;
            return this;
        }

        public IHttpRequest SetData(IDictionary requestData)
        {
            RequestData = requestData;
            return this;
        }

        public IHttpRequest SetHeader(IDictionary headers)
        {
            Headers = headers;
            return this;
        }

        public IHttpRequest SetRetry(int retryTime, Func<IHttpResponse, bool> withRetry = null)
        {
            RetryTime = retryTime;
            WithRetry = withRetry;
            return this;
        }

        public IHttpRequest SetResponse(Action<IHttpResponse> onResponse)
        {
            OnResponse = onResponse;
            return this;
        }

        public IHttpRequest SetAuthorization(string authorization)
        {
            CustomAuth = authorization;
            return this;
        }

        public IHttpRequest Send() => HttpHandler.Instance.Request(this);
    }
}