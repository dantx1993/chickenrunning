using System;
using System.Collections;
using System.Collections.Generic;
using System.Net.Http;
using UnityEngine;

namespace TheArchitect.Unity.Network.Http
{
    public interface IHttpRequest
    {
        int RedirectLimit { get; set; }

        string CustomUrl { get; set; }

        string Path { get; set; }

        int TimeOut { get; set; }

        HttpMethod Method { get; set; }

        IDictionary RequestData { get; set; }

        IDictionary Headers { get; set; }

        Action<int> OnProgress { get; set; }

        Action<IHttpResponse> OnResponse { get; set; }

        HttpEncoding Encoding { get; set; }

        string CustomAuth { get; set; }

        string PublicKey { get; set; }

        DateTime CreatedAt { get; }

        int RetryTime { get; set; }

        Func<IHttpResponse, bool> WithRetry { get; set; }

        IHttpRequest SetCustomUrl(string url);

        IHttpRequest SetTimeout(int timeout);

        IHttpRequest SetEncoding(HttpEncoding encoding);

        IHttpRequest SetProgress(Action<int> onProgress);

        IHttpRequest SetAuthorization(string authorization);

        IHttpRequest SetPublicKey(string publicKey);

        IHttpRequest SetMethod(HttpMethod method);

        IHttpRequest SetData(IDictionary requestData);

        IHttpRequest SetHeader(IDictionary header);

        IHttpRequest SetRetry(int retryTime, Func<IHttpResponse, bool> withRetry = null);

        IHttpRequest SetResponse(Action<IHttpResponse> OnResponse);

        IHttpRequest Send();
    }
}