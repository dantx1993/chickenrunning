using TheArchitect.Unity.Network.Http;
using System.Collections;
using System.Collections.Generic;

namespace TheArchitect.Unity.API
{
    public class BaseAPI
    {
        protected IHttpRequest PostRaw<T>(
          string apiPath,
          Dictionary<string, object> postData,
          DelegateHttpCallback<T> callback,
          HttpEncoding encoding = HttpEncoding.Unicode)
          where T : IDataModel
        {
            return HttpHandler.Instance.Get(apiPath, callback).SetData(postData).SetEncoding(encoding).SetMethod(HttpMethod.POST_RAW);
        }

        protected IHttpRequest Post<T>(
          string apiPath,
          Dictionary<string, object> postData,
          DelegateHttpCallback<T> callback,
          HttpEncoding encoding = HttpEncoding.Unicode)
          where T : IDataModel
        {
            return HttpHandler.Instance.Get(apiPath, callback).SetData(postData).SetEncoding(encoding).SetMethod(HttpMethod.POST);
        }

        protected IHttpRequest Get<T>(
          string apiPath,
          Dictionary<string, object> postData,
          DelegateHttpCallback<T> callback,
          HttpEncoding encoding = HttpEncoding.Unicode)
          where T : IDataModel
        {
            return HttpHandler.Instance.Get(apiPath, callback).SetData(postData).SetEncoding(encoding).SetMethod(HttpMethod.GET);
        }

        protected IHttpRequest Put<T>(
          string apiPath,
          Dictionary<string, object> postData,
          DelegateHttpCallback<T> callback,
          HttpEncoding encoding = HttpEncoding.Unicode)
          where T : IDataModel
        {
            return HttpHandler.Instance.Get(apiPath, callback).SetData(postData).SetEncoding(encoding).SetMethod(HttpMethod.PUT);
        }

        protected IHttpRequest Delete<T>(
          string apiPath,
          Dictionary<string, object> postData,
          DelegateHttpCallback<T> callback,
          HttpEncoding encoding = HttpEncoding.Unicode)
          where T : IDataModel
        {
            return HttpHandler.Instance.Get(apiPath, callback).SetData(postData).SetEncoding(encoding).SetMethod(HttpMethod.DELETE);
        }

        protected IHttpRequest PostRaw<T>(
          string apiPath,
          Dictionary<string, object> postData,
          DelegateHttpCallbackList<T> callback,
          HttpEncoding encoding = HttpEncoding.Unicode)
          where T : IDataModel
        {
            return HttpHandler.Instance.GetList(apiPath, callback).SetData(postData).SetEncoding(encoding).SetMethod(HttpMethod.POST_RAW);
        }

        protected IHttpRequest Post<T>(
          string apiPath,
          Dictionary<string, object> postData,
          DelegateHttpCallbackList<T> callback,
          HttpEncoding encoding = HttpEncoding.Unicode)
          where T : IDataModel
        {
            return HttpHandler.Instance.GetList(apiPath, callback).SetData(postData).SetEncoding(encoding).SetMethod(HttpMethod.POST);
        }

        protected IHttpRequest Get<T>(
          string apiPath,
          Dictionary<string, object> postData,
          DelegateHttpCallbackList<T> callback,
          HttpEncoding encoding = HttpEncoding.Unicode)
          where T : IDataModel
        {
            return HttpHandler.Instance.GetList(apiPath, callback).SetData(postData).SetEncoding(encoding).SetMethod(HttpMethod.GET);
        }

        protected IHttpRequest Put<T>(
          string apiPath,
          Dictionary<string, object> postData,
          DelegateHttpCallbackList<T> callback,
          HttpEncoding encoding = HttpEncoding.Unicode)
          where T : IDataModel
        {
            return HttpHandler.Instance.GetList(apiPath, callback).SetData(postData).SetEncoding(encoding).SetMethod(HttpMethod.PUT);
        }

        protected IHttpRequest Delete<T>(
          string apiPath,
          Dictionary<string, object> postData,
          DelegateHttpCallbackList<T> callback,
          HttpEncoding encoding = HttpEncoding.Unicode)
          where T : IDataModel
        {
            return HttpHandler.Instance.GetList(apiPath, callback).SetData(postData).SetEncoding(encoding).SetMethod(HttpMethod.DELETE);
        }
    }
}
