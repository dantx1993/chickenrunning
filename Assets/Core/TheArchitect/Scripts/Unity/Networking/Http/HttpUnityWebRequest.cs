using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

using TheArchitect.Extensions;
using TheArchitect.Utils;

using UnityEngine;
using UnityEngine.Networking;

namespace TheArchitect.Unity.Network.Http
{
    public class HttpUnityWebRequest : IHttp
    {
        private IServerMode _serverMode;

        public void Init(IServerMode serverMode) => _serverMode = serverMode;

        public void Request(IHttpRequest request) => DoRequest(request, Guid.NewGuid().ToString(), 0);

        private void DoRequest(IHttpRequest request, string request_id, int retryNumber) => ModuleHandler.Thread.RunCoroutine(CreateWWWRequest(request, request_id, retryNumber));

        private IEnumerator CreateWWWRequest(IHttpRequest request, string request_id, int retryNumber = 0)
        {
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();
            string url = request.CustomUrl;
            if (string.IsNullOrEmpty(request.CustomUrl))
                url = request.Path.StartsWith("http") ? request.Path : _serverMode.GetBaseUrl(request.Path);
            string encodeGetParams = string.Empty;
            if (request.Method == HttpMethod.POST || request.Method == HttpMethod.POST_RAW)
            {
                if (request.RequestData == null)
                    request.RequestData = new Dictionary<string, string>();
                request.RequestData["request_id"] = Guid.NewGuid().ToString();
            }
            Dictionary<string, string> headers = new Dictionary<string, string>(HttpHandler.Instance.Headers);
            if (request.Headers != null && request.Headers.Count > 0)
            {
                headers = new Dictionary<string, string>();
                foreach (string key in request.Headers.Keys)
                {
                    string value = request.Headers[key].ToString();
                    headers.Add(key, value);
                    value = null;
                }
            }
            if (request.CustomAuth != null)
            {
                if (request.CustomAuth == string.Empty)
                    headers.Remove("Authorization");
                else
                    headers["Authorization"] = request.CustomAuth;
            }
            WWWForm form = null;
            if (request.RequestData != null && request.RequestData.Count > 0)
            {
                form = new WWWForm();
                foreach (string key in request.RequestData.Keys)
                {
                    object obj = request.RequestData[key];
                    if (obj is byte[])
                    {
                        form.AddBinaryData(key, obj as byte[]);
                    }
                    else
                    {
                        string value = obj.ToString();
                        form.AddField(key, value);
                        encodeGetParams += string.Format("&{0}={1}", key, value);
                        value = null;
                    }
                    obj = null;
                }
            }
            if (!string.IsNullOrEmpty(encodeGetParams))
                encodeGetParams = "?" + encodeGetParams.Substring(1, encodeGetParams.Length - 1);
            UnityWebRequest www;
            if (request.Method == HttpMethod.GET)
                www = UnityWebRequest.Get(url + encodeGetParams);
            else if (request.Method == HttpMethod.PUT || request.Method == HttpMethod.POST_RAW)
            {
                string jsonData = JsonUtils.Serialize(request.RequestData);
                if (request.Encoding == HttpEncoding.UTF8)
                    jsonData = JsonUtils.JsonUnicodeToUTF8(jsonData);
                www = UnityWebRequest.Put(url, jsonData);
                if (request.Method == HttpMethod.POST_RAW)
                    www.method = "POST";
                jsonData = null;
            }
            else
                www = request.Method != HttpMethod.POST ? (request.Method != HttpMethod.HEAD ? (request.Method != HttpMethod.DELETE ? UnityWebRequest.Get(url) : UnityWebRequest.Delete(url)) : UnityWebRequest.Head(url)) : UnityWebRequest.Post(url, form);
            www.SetRequestHeader("Content-Type", "application/json; charset=UTF-8");
            www.timeout = request.TimeOut;
            if (headers != null)
            {
                foreach (string key in headers.Keys)
                    www.SetRequestHeader(key, headers[key].ToString());
            }
            if (AppSetting.EnableVerboseLog)
                Log.Info(ColorUtils.GetTextColor(Color.yellow, "HttpRequest") + "\n" + url + (request.Method == HttpMethod.GET ? encodeGetParams : string.Empty) + "\n" + string.Format("Method: {0}\n", request.Method) + "Post: " + (request.Encoding == HttpEncoding.Unicode ? request.RequestData.ToJsonFormatTA() : JsonUtils.JsonUnicodeToUTF8(request.RequestData.ToJsonFormatTA())) + "\nHeaders: " + (request.Encoding == HttpEncoding.Unicode ? headers.ToJsonFormatTA() : JsonUtils.JsonUnicodeToUTF8(headers.ToJsonFormatTA())));
            www.redirectLimit = request.RedirectLimit;
            if (!string.IsNullOrWhiteSpace(request.PublicKey))
                www.certificateHandler = new CustomCertificateHandler(request.PublicKey);
            float progress = 0.0f;
            while (request.OnProgress != null && !www.isDone && (double)progress < 1.0)
            {
                if ((double)Math.Abs(progress - www.downloadProgress) > 1.40129846432482E-45)
                {
                    progress = www.downloadProgress;
                    request.OnProgress(Mathf.FloorToInt(progress * 100f));
                }
                yield return null;
            }
            yield return www.SendWebRequest();
            stopwatch.Stop();
            HttpResponse response = CreateResponse(request, www, stopwatch);
            if (retryNumber < request.RetryTime && request.WithRetry(response))
            {
                yield return new WaitForSecondsRealtime(Mathf.Pow(2f, retryNumber));
                ++retryNumber;
                DoRequest(request, request_id, retryNumber);
            }
            else
            {
                request.OnResponse?.Invoke(response);
            }
            www.Dispose();
        }

        private static HttpResponse CreateResponse(
          IHttpRequest request,
          UnityWebRequest www,
          Stopwatch stopwatch)
        {
            HttpResponse response = new HttpResponse(request, www.downloadHandler == null ? "" : www.downloadHandler.text, string.IsNullOrEmpty(www.error) ? "" : www.error, www.downloadHandler?.data, www.GetResponseHeaders())
            {
                Status = Convert.ToInt32(www.responseCode)
            };
            if (!string.IsNullOrEmpty(www.error))
            {
                if (!string.IsNullOrEmpty(www.downloadHandler.text) && www.downloadHandler.text.Contains("{") && www.downloadHandler.text.Contains("}"))
                {
                    try
                    {
                        Dictionary<string, object> dictionary = www.downloadHandler.text.JsonToObjectTA<Dictionary<string, object>>();
                        if (!(dictionary["error"] is List<object> objectList))
                        {
                            response.Error = dictionary["error"].ToString();
                        }
                        else
                        {
                            StringBuilder stringBuilder = new StringBuilder();
                            foreach (object obj in objectList)
                                stringBuilder.AppendLine(obj.ToString());
                            response.Error = stringBuilder.ToString();
                        }
                    }
                    catch
                    {
                    }
                }
            }
            if (AppSetting.EnableVerboseLog)
            {
                Dictionary<string, object> dictionary = new Dictionary<string, object>()
                {
                    {
                        "Status",
                        response.Status
                    }
                };
                if (response.Status == 0)
                    dictionary.Add("Error", www.error);
                else
                    dictionary.Add("Response", www.downloadHandler?.text);
                string str = www.downloadHandler?.text;
                try
                {
                    str = dictionary.ToJsonFormatTA();
                }
                catch
                {
                }
                stopwatch.Stop();
                Log.Info(string.Format("{0} - [{1}ms]\n", ColorUtils.GetTextColor(Color.cyan, "HttpResponse"), stopwatch.ElapsedMilliseconds) + www.url + "\n" + str);
            }
            return response;
        }
    }
}
