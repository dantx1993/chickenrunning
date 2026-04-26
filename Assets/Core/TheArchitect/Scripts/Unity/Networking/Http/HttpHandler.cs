using System;
using System.Collections.Generic;
using UnityEngine;
using TheArchitect.Extensions;

namespace TheArchitect.Unity.Network.Http
{
    public class HttpHandler : Singleton<HttpHandler>
    {
        private readonly Dictionary<string, string> _headers = new Dictionary<string, string>();
        private IHttp _http;

        public Action<IHttpResponse> PreHandleResponse;
        public Action<IHttpResponse> PreHandleBytes;

        protected override void Init()
        {
            gameObject.isStatic = true;
            gameObject.hideFlags = (HideFlags)61;
            LoadConfig(TheArchitectAppication.Setting.ServerModeHttp);
            PreHandleResponse += new Action<IHttpResponse>(PreProcessHttp);
            PreHandleBytes += new Action<IHttpResponse>(PreProcessHttp);
        }

        public void LoadConfig(IServerMode mode)
        {
            _http = new HttpUnityWebRequest();
            _http.Init(mode);
        }

        public void PreProcessHttp(IHttpResponse response)
        {
            HttpResult error = response.GetError();
            if (error == null || error.statusCode == 200)
                return;
            TheArchitectAppication.Dispatcher.SetHttpError(error);
        }

        public IHttpRequest GetByte(string url, DelegateHttpCallbackByte callback) => new HttpRequest(url).SetResponse(resp =>
        {
            PreHandleBytes?.Invoke(resp);
            callback?.Invoke(resp.GetError(), (byte[])resp.Data);
        });

        public IHttpRequest Get(string url, DelegateHttpCallbackText callback) => new HttpRequest(url).SetResponse(resp =>
        {
            PreHandleResponse?.Invoke(resp);
            DelegateHttpCallbackText httpCallbackText = callback;
            callback?.Invoke(resp.GetError(), resp.Content);
        });

        public IHttpRequest Get<T>(string url, DelegateHttpCallback<T> callback) where T : IDataModel => new HttpRequest(url).SetResponse(resp =>
        {
            PreHandleResponse?.Invoke(resp);
            if (callback == null)
                return;
            T data = default;
            if (string.IsNullOrEmpty(resp.Error) && !string.IsNullOrEmpty(resp.Content))
                data = resp.Content.JsonToObjectTA<T>();
            callback(resp.GetError(), data);
        });

        public IHttpRequest GetList<T>(string url, DelegateHttpCallbackList<T> callback) where T : IDataModel => new HttpRequest(url).SetResponse(resp =>
        {
            PreHandleResponse?.Invoke(resp);
            if (callback == null)
                return;
            List<T> data = null;
            if (string.IsNullOrEmpty(resp.Error) && !string.IsNullOrEmpty(resp.Content))
                data = resp.Content.JsonToObjectTA<List<T>>();
            callback(resp.GetError(), data);
        });

        public IHttpRequest Request(HttpRequest httpRequest)
        {
            _http.Request(httpRequest);
            return httpRequest;
        }

        public void SetAuthorization(IAuthorization authorization)
        {
            if (authorization == null)
                return;
            SetHeader("Authorization", authorization.GetAuthorizationValue());
        }

        public Dictionary<string, string> Headers => _headers;

        public void SetHeader(string key, string data)
        {
            if (_headers.ContainsKey(key))
                _headers[key] = data;
            else
                _headers.Add(key, data);
        }

        public void RemoveHeader(string key)
        {
            if (!_headers.ContainsKey(key))
                return;
            _headers.Remove(key);
        }

        public void ClearHeader() => _headers.Clear();
    }
}