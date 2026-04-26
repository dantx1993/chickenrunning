using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

using TheArchitect.Attributes;
using TheArchitect.Common.Injection;
using TheArchitect.Extensions;
using TheArchitect.Unity.Injection;
using TheArchitect.Unity.Utils;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TheArchitect.Unity
{
    public sealed class TheArchitectAppication : Singleton<TheArchitectAppication>
    {
        private AppConfig _appConfig;
        private EventDispatcher _dispatcher;
        // private int _defaultScreenTimeout;

        public static ITheArchitechClientSettings Setting
        {
            get
            {
                if (Instance._appConfig == null)
                    Instance._appConfig = new AppConfig();
                return Instance._appConfig.Setting;
            }
        }
        public static EventDispatcher Dispatcher
        {
            get
            {
                if (Instance._dispatcher == null)
                    Instance._dispatcher = new EventDispatcher();
                return Instance._dispatcher;
            }
        }

        protected override void Init()
        {
            this.gameObject.isStatic = true; // Set StaticEditorFlags => include in their precomputations in Unity Editor
            this.gameObject.hideFlags = HideFlags.HideAndDontSave; // Object not shown in Hierarchy, not saved to Scenes, and can be destroy by owner
            Dispatcher.OnChangeScene += new Action<string, string>(Dispatcher_onChangeScene);
            if (AppSetting.EnableLogViewer)
            {
                // Enable LogViewer in here
            }
            Loom.Initialize();

            // IUnityProject injection = ServiceProvider.CreateInjection<IUnityProject>("Assembly-CSharp");
            // if (injection == null || injection.Socket == null)
            //     return;
            // Observable.EveryUpdate().TakeUntilDestroy<long>((Component)this).Subscribe<long>((Action<long>)(tick => ModuleHandler.Socket.OnUpdate()));

            LoadServiceInjection();
        }

        private void LoadServiceInjection()
        {
            Assembly assembly = Assembly.Load(ServiceProvider.UNITY_ASSEMBLY);
            if (assembly == null)
                return;
            List<IServiceInjection> modules = assembly.GetModules<IServiceInjection>();
            List<IServiceInjection> orderedInjections = new List<IServiceInjection>();
            List<IServiceInjection> normalInjection = new List<IServiceInjection>();
            modules.ForEach(serviceInjection =>
            {
                if (serviceInjection.GetType().GetCustomAttribute<InjectionOrderAttribute>() != null)
                {
                    orderedInjections.Add(serviceInjection);
                }
                else
                {
                    normalInjection.Add(serviceInjection);
                }
            });
            List<IServiceInjection> list = orderedInjections
                .OrderBy(p => p.GetType().GetCustomAttribute<InjectionOrderAttribute>().Order)
                .ToList();
            list.AddRange(normalInjection);
            list.ForEach(serviceInjection =>
            {
                try
                {
                    serviceInjection.OnServiceInit();
                }
                catch (Exception ex)
                {
                    Debug.LogException(ex);
                }
            });
        }
        private void InitAfterSceneLoadService()
        {
            Assembly assembly = Assembly.Load(ServiceProvider.UNITY_ASSEMBLY);
            if (assembly == null)
                return;
            List<IAfterSceneLoadServiceInjection> modules = assembly.GetModules<IAfterSceneLoadServiceInjection>();
            List<IAfterSceneLoadServiceInjection> orderedInjections = new List<IAfterSceneLoadServiceInjection>();
            List<IAfterSceneLoadServiceInjection> normalInjection = new List<IAfterSceneLoadServiceInjection>();
            modules.ForEach(serviceInjection =>
            {
                if (serviceInjection.GetType().GetCustomAttribute<InjectionOrderAttribute>() != null)
                {
                    orderedInjections.Add(serviceInjection);
                }
                else
                {
                    normalInjection.Add(serviceInjection);
                }
            });
            List<IAfterSceneLoadServiceInjection> list = orderedInjections
                .OrderBy(p => p.GetType().GetCustomAttribute<InjectionOrderAttribute>().Order)
                .ToList();
            list.AddRange(normalInjection);
            list.ForEach(serviceInjection =>
            {
                try
                {
                    serviceInjection.OnServiceInit();
                }
                catch (Exception ex)
                {
                    Debug.LogException(ex);
                }
            });
        }

        private void Dispatcher_onChangeScene(string fromScene, string toScene) => SceneManager.LoadSceneAsync(toScene);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
        private static void Bootstrap()
        {
            Startup();
            Instance.Load();
        }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void AfterSceneLoad()
        {
            Instance.InitAfterSceneLoadService();
        }

        public static void Startup()
        {
            ServiceProvider.RegisterInjection<ILogsInjection, UnityLogInjection>(ServiceProvider.UNITY_ASSEMBLY);
            ServiceProvider.RegisterInjection<ITheArchitectJsonInjection, UnityJsonInjection>(ServiceProvider.UNITY_ASSEMBLY);
            ServiceProvider.RegisterInjection<IConfigInjection, UnityConfigInjection>(ServiceProvider.UNITY_ASSEMBLY);
        }
    }
}