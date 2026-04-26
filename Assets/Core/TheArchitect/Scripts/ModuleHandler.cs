using System;
using System.Collections.Generic;

using TheArchitect.Unity.API;
using TheArchitect.Unity.Sounds;
using TheArchitect.Unity.Threading;

namespace TheArchitect
{
    public static class ModuleHandler
    {
        private static Dictionary<string, BaseAPI> _apis = new Dictionary<string, BaseAPI>();
        public static SoundHandler Sound => SoundHandler.Instance;
        public static ThreadHandler Thread => ThreadHandler.Instance;

        public static T RESTful<T>() where T : BaseAPI, new()
        {
            Type type = typeof(T);
            if (_apis.ContainsKey(type.Name))
                return (T)_apis[type.Name];
            T obj = new T();
            _apis.Add(type.Name, obj);
            return obj;
        }
    }
}
