using System.Collections;
using System;
using System.Collections.Generic;
using UnityEngine;

using TheArchitect.Attributes;

namespace TheArchitect.Unity
{
    [Resource(isDontDestroyOnLoad: false)]
    public sealed class ObjectPool : Singleton<ObjectPool>
    {
        public enum StartupPoolMode
        {
            Awake,
            Start,
            CallManually,
        }
        [System.Serializable]
        public class StartupPool
        {
            public int size;
            public GameObject prefab;
        }
        // Temp List to do something...
        private static List<GameObject> _tempList = new List<GameObject>();
        // Pooled Objects => Key is Prefab, Value is Pool
        private readonly Dictionary<GameObject, List<GameObject>> _pooledObjects = new Dictionary<GameObject, List<GameObject>>();
        // Spawned Objects => Key is Spawned Object, Value is Prefab
        private readonly Dictionary<GameObject, GameObject> _spawnedObjects = new Dictionary<GameObject, GameObject>();
        // Startup Pool Mode:
        private ObjectPool.StartupPoolMode _startupPoolMode = ObjectPool.StartupPoolMode.Awake;
        // Startup Pool
        private StartupPool[] _startupPools;
        // Check is Create Pool in Awake or Start:
        private bool _startupPoolCreated;

        private void Awake() 
        {
            if (_startupPoolMode != StartupPoolMode.Awake)
                return;
            CreateStartupPools();   
        }
        private void Start() 
        {
            if (_startupPoolMode != StartupPoolMode.Start)
                return;
            CreateStartupPools();
        }

        #region INITIALIZE
        /// <summary>
        /// Create Startup Pool by _startupPools
        /// </summary>
        private static void CreateStartupPools()
        {
            if (Instance._startupPoolCreated)
                return;
            Instance._startupPoolCreated = true;
            StartupPool[] startupPools = Instance._startupPools;
            if(startupPools != null && (uint)startupPools.Length > 0U)
            {
                foreach (var item in startupPools)
                {
                    CreatePool(item.prefab, item.size);
                }
            }
        }
        /// <summary>
        /// Set Default Startup Pools
        /// </summary>
        /// <param name="pools">Startup Pools</param>
        internal static void SetDefaultStartupPools(StartupPool[] pools) => Instance._startupPools = pools;

        /// <summary>
        /// Create Pool
        /// </summary>
        /// <param name="prefab">prefab</param>
        /// <param name="initialPoolSize">initial size of pool</param>
        public static void CreatePool(GameObject prefab, int initialPoolSize)
        {
            // If prefab == null or create pool of this prefab before => return
            if (prefab == null || Instance._pooledObjects.ContainsKey(prefab))
            {
                return;
            }
            // Create new Pool
            List<GameObject> goList = new List<GameObject>();
            Instance._pooledObjects.Add(prefab, goList);
            // Create new GO in Pool
            if (initialPoolSize > 0)
            {
                // Covering new GO is active = false
                bool activeSelf = prefab.activeSelf;
                prefab.SetActive(false);
                Transform transform = Instance.transform;
                while (goList.Count < initialPoolSize)
                {
                    GameObject gameObject = Instantiate(prefab);
                    gameObject.transform.SetParent(transform);
                    goList.Add(gameObject);
                }
                // Return active status for prefab
                prefab.SetActive(activeSelf);
            }
        }
        /// <summary>
        /// Create Pool in generic
        /// </summary>
        /// <typeparam name="T">Type of prefab</typeparam>
        /// <param name="prefab">prefab</param>
        /// <param name="initialPoolSize">initial size of pool</param>
        public static void CreatePool<T>(T prefab, int initialPoolSize) where T : Component => CreatePool(prefab.gameObject, initialPoolSize);
        #endregion

        #region SPAWN
        #region Spawn GameObject by Prefab
        /// <summary>
        /// Spawn GameObject By Prefab
        /// </summary>
        /// <param name="prefab">Prefab</param>
        /// <returns>Return Spawned GameObject</returns>
        public static GameObject Spawn(GameObject prefab)
        {
            return Spawn(prefab, null, Vector3.zero, Quaternion.identity);
        }
        /// <summary>
        /// Spawn GameObject By Prefab
        /// </summary>
        /// <param name="prefab">Prefab</param>
        /// <param name="parent">Parent</param>
        /// <returns>Return Spawned GameObject</returns>
        public static GameObject Spawn(GameObject prefab, Transform parent)
        {
            return Spawn(prefab, parent, Vector3.zero, Quaternion.identity);
        }
        /// <summary>
        /// Spawn GameObject By Prefab
        /// </summary>
        /// <param name="prefab">Prefab</param>
        /// <param name="position">Local Position</param>
        /// <returns>Return Spawned GameObject</returns>
        public static GameObject Spawn(GameObject prefab, Vector3 position)
        {
            return Spawn(prefab, null, position, Quaternion.identity);
        }
        /// <summary>
        /// Spawn GameObject By Prefab
        /// In this case, Parent = null
        /// </summary>
        /// <param name="prefab">Prefab</param>
        /// <param name="rotation">Local Rotation</param>
        /// <returns>Return Spawned GameObject</returns>
        public static GameObject Spawn(GameObject prefab, Quaternion rotation)
        {
            return Spawn(prefab, null, Vector3.zero, rotation);
        }
        /// <summary>
        /// Spawn GameObject By Prefab
        /// In this case, Parent = null
        /// </summary>
        /// <param name="prefab">Prefab</param>
        /// <param name="position">Local Position</param>
        /// <param name="rotation">Local Rotation</param>
        /// <returns>Return Spawned GameObject</returns>
        public static GameObject Spawn(GameObject prefab, Vector3 position, Quaternion rotation)
        {
            return Spawn(prefab, (Transform)null, position, rotation);
        }
        /// <summary>
        /// Spawn GameObject By Prefab
        /// </summary>
        /// <param name="prefab">Prefab</param>
        /// <param name="parent">Parent</param>
        /// <param name="position">Local Positon</param>
        /// <returns>Return Spawned GameObject</returns>
        public static GameObject Spawn(GameObject prefab, Transform parent, Vector3 position)
        {
            return Spawn(prefab, parent, position, Quaternion.identity);
        }
        /// <summary>
        /// Spawn GameObject By Prefab
        /// </summary>
        /// <param name="prefab">Prefab</param>
        /// <param name="parent">Parent</param>
        /// <param name="rotation">Local Rotation</param>
        /// <returns>Return Spawned GameObject</returns>
        public static GameObject Spawn(GameObject prefab, Transform parent, Quaternion rotation)
        {
            return Spawn(prefab, parent, Vector3.zero, rotation);
        }
        /// <summary>
        /// Spawn GameObject By Prefab
        /// </summary>
        /// <param name="prefab">Prefab</param>
        /// <param name="parent">Parent</param>
        /// <param name="position">Local Position</param>
        /// <param name="rotation">Local Rotation</param>
        /// <returns>Return Spawned GameObject</returns>
        public static GameObject Spawn(GameObject prefab, Transform parent, Vector3 position, Quaternion rotation)
        {
            GameObject newGO = null;

            List<GameObject> goList;
            // Get Pooled Objects
            if (Instance._pooledObjects.TryGetValue(prefab, out goList))
            {
                // Try to get available object from pooled
                if (goList.Count > 0)
                {
                    // Covering object get in pooled != null
                    while (newGO == null && goList.Count > 0)
                    {
                        newGO = goList[0];
                        goList.RemoveAt(0);
                    }
                    if (newGO != null)
                    {
                        newGO.transform.SetParent(parent);
                        newGO.transform.localPosition = position;
                        newGO.transform.localRotation = rotation;
                        newGO.SetActive(true);
                        Instance._spawnedObjects.Add(newGO, prefab);
                        return newGO;
                    }
                }
                // Spawn new if can't get in pooled
                newGO = Instantiate(prefab);
                newGO.transform.SetParent(parent);
                newGO.transform.localPosition = position;
                newGO.transform.localRotation = rotation;
                Instance._spawnedObjects.Add(newGO, prefab);
                return newGO;
            }
            // Spawn new and register in pool if haven't spawn this prefab before
            newGO = Instantiate(prefab);
            newGO.transform.SetParent(parent);
            newGO.transform.localPosition = position;
            newGO.transform.localRotation = rotation;
            Instance._spawnedObjects.Add(newGO, prefab);
            Instance._pooledObjects.Add(prefab, new List<GameObject>());
            return newGO;
        }
        #endregion
        #region Spawn GameObject by Resource Path
        /// <summary>
        /// Spawn GameObject By Resource Path
        /// </summary>
        /// <param name="resourcePath">Resource Path</param>
        /// <returns>Return Spawned GameObject</returns>
        public static GameObject Spawn(string resourcePath)
        {
            GameObject prefab = Resources.Load<GameObject>(resourcePath);
            return Spawn(prefab);
        }
        /// <summary>
        /// Spawn GameObject By Resource Path
        /// </summary>
        /// <param name="resourcePath">Resource Path</param>
        /// <param name="parent">Parent</param>
        /// <returns>Return Spawned GameObject</returns>
        public static GameObject Spawn(string resourcePath, Transform parent)
        {
            GameObject prefab = Resources.Load<GameObject>(resourcePath);
            return Spawn(prefab, parent);
        }
        /// <summary>
        /// Spawn GameObject By Resource Path
        /// In this case, parent = null
        /// </summary>
        /// <param name="resourcePath">Resource Path</param>
        /// <param name="position">Local Position</param>
        /// <returns>Return Spawned GameObject</returns>
        public static GameObject Spawn(string resourcePath, Vector3 position)
        {
            GameObject prefab = Resources.Load<GameObject>(resourcePath);
            return Spawn(prefab, position);
        }
        /// <summary>
        /// Spawn GameObject By Resource Path
        /// In this case, parent = null
        /// </summary>
        /// <param name="resourcePath">Resource Path</param>
        /// <param name="rotation">Local Rotation</param>
        /// <returns>Return Spawned GameObject</returns>
        public static GameObject Spawn(string resourcePath, Quaternion rotation)
        {
            GameObject prefab = Resources.Load<GameObject>(resourcePath);
            return Spawn(prefab, rotation);
        }
        /// <summary>
        /// Spawn GameObject By Resource Path
        /// In this case, parent = null
        /// </summary>
        /// <param name="resourcePath">Resource Path</param>
        /// <param name="position">Local Position</param>
        /// <param name="rotation">Local Rotation</param>
        /// <returns>Return Spawned GameObject</returns>
        public static GameObject Spawn(string resourcePath, Vector3 position, Quaternion rotation)
        {
            GameObject prefab = Resources.Load<GameObject>(resourcePath);
            return Spawn(prefab, position, rotation);
        }
        /// <summary>
        /// Spawn GameObject By Resource Path
        /// </summary>
        /// <param name="resourcePath">Resource Path</param>
        /// <param name="parent">Parent</param>
        /// <param name="position">Local Position</param>
        /// <returns>Return Spawned GameObject</returns>
        public static GameObject Spawn(string resourcePath, Transform parent, Vector3 position)
        {
            GameObject prefab = Resources.Load<GameObject>(resourcePath);
            return Spawn(prefab, parent, position);
        }
        /// <summary>
        /// Spawn GameObject By Resource Path
        /// </summary>
        /// <param name="resourcePath">Resource Path</param>
        /// <param name="parent">Parent</param>
        /// <param name="rotation">Local Rotation</param>
        /// <returns>Return Spawned GameObject</returns>
        public static GameObject Spawn(string resourcePath, Transform parent, Quaternion rotation)
        {
            GameObject prefab = Resources.Load<GameObject>(resourcePath);
            return Spawn(prefab, parent, rotation);
        }
        /// <summary>
        /// Spawn GameObject By Resource Path
        /// </summary>
        /// <param name="resourcePath">Resource Path</param>
        /// <param name="parent">Parent</param>
        /// <param name="position">Local Position</param>
        /// <param name="rotation">Local Rotation</param>
        /// <returns>Return Spawned GameObject</returns>
        public static GameObject Spawn(string resourcePath, Transform parent, Vector3 position, Quaternion rotation)
        {
            GameObject prefab = Resources.Load<GameObject>(resourcePath);
            return Spawn(prefab, parent, position, rotation);
        }
        #endregion

        #region Spawn Generic Object by Prefab
        /// <summary>
        /// Spawn Generic Object by Prefab
        /// </summary>
        /// <typeparam name="T">Type of Prefab</typeparam>
        /// <param name="prefab">Prefab</param>
        /// <returns>Return Spawned Generic Object</returns>
        public static T Spawn<T>(T prefab) where T : Component
        {
            return Spawn(prefab.gameObject).GetComponent<T>();
        }
        /// <summary>
        /// Spawn Generic Object by Prefab
        /// </summary>
        /// <typeparam name="T">Type of Prefab</typeparam>
        /// <param name="prefab">Prefab</param>
        /// <param name="parent">Parent</param>
        /// <returns>Return Spawned Generic Object</returns>
        public static T Spawn<T>(T prefab, Transform parent) where T : Component
        {
            return Spawn(prefab.gameObject, parent).GetComponent<T>();
        }
        /// <summary>
        /// Spawn Generic Object by Prefab
        /// </summary>
        /// <typeparam name="T">Type of Prefab</typeparam>
        /// <param name="prefab">Prefab</param>
        /// <param name="position">Local Position</param>
        /// <returns>Return Spawned Generic Object</returns>
        public static T Spawn<T>(T prefab, Vector3 position) where T : Component
        {
            return Spawn(prefab.gameObject, position).GetComponent<T>();
        }
        /// <summary>
        /// Spawn Generic Object by Prefab
        /// </summary>
        /// <typeparam name="T">Type of Prefab</typeparam>
        /// <param name="prefab">Prefab</param>
        /// <param name="rotation">Local Rotation</param>
        /// <returns>Return Spawned Generic Object</returns>
        public static T Spawn<T>(T prefab, Quaternion rotation) where T : Component
        {
            return Spawn(prefab.gameObject, rotation).GetComponent<T>();
        }
        /// <summary>
        /// Spawn Generic Object by Prefab
        /// </summary>
        /// <typeparam name="T">Type of Prefab</typeparam>
        /// <param name="prefab">Prefab</param>
        /// <param name="position">Local Position</param>
        /// <param name="rotation">Local Rotation</param>
        /// <returns>Return Spawned Generic Object</returns>
        public static T Spawn<T>(T prefab, Vector3 position, Quaternion rotation) where T : Component
        {
            return Spawn(prefab.gameObject, position, rotation).GetComponent<T>();
        }
        /// <summary>
        /// Spawn Generic Object by Prefab
        /// </summary>
        /// <typeparam name="T">Type of Prefab</typeparam>
        /// <param name="prefab">Prefab</param>
        /// <param name="parent">Parent</param>
        /// <param name="position">Local Position</param>
        /// <returns>Return Spawned Generic Object</returns>
        public static T Spawn<T>(T prefab, Transform parent, Vector3 position) where T : Component
        {
            return Spawn(prefab.gameObject, parent, position).GetComponent<T>();
        }
        /// <summary>
        /// Spawn Generic Object by Prefab
        /// </summary>
        /// <typeparam name="T">Type of Prefab</typeparam>
        /// <param name="prefab">Prefab</param>
        /// <param name="parent">Parent</param>
        /// <param name="rotation">Local Ratation</param>
        /// <returns>Return Spawned Generic Object</returns>
        public static T Spawn<T>(T prefab, Transform parent, Quaternion rotation) where T : Component
        {
            return Spawn(prefab.gameObject, parent, rotation).GetComponent<T>();
        }
        /// <summary>
        /// Spawn Generic Object by Prefab
        /// </summary>
        /// <typeparam name="T">Type of Prefab</typeparam>
        /// <param name="prefab">Prefab</param>
        /// <param name="parent">Parent</param>
        /// <param name="position">Local Position</param>
        /// <param name="rotation">Local Rotation</param>
        /// <returns>Return Spawned Generic Object</returns>
        public static T Spawn<T>(T prefab, Transform parent, Vector3 position, Quaternion rotation) where T : Component
        {
            return Spawn(prefab.gameObject, parent, position, rotation).GetComponent<T>();
        }
        #endregion

        #region Spawn Ganeric Object by Resource Path
        /// <summary>
        /// Spawn Generic Object from Resource Path
        /// </summary>
        /// <typeparam name="T">Type of Object</typeparam>
        /// <param name="resourcePath">Resource Path</param>
        /// <returns></returns>
        public static T Spawn<T>(string resourcePath) where T : Component
        {
            T prefab = Resources.Load<T>(resourcePath);
            return Spawn<T>(prefab);
        }
        /// <summary>
        /// Spawn Generic Object from Resource Path
        /// </summary>
        /// <typeparam name="T">Type of Object</typeparam>
        /// <param name="resourcePath">Resource Path</param>
        /// <param name="parent">Parent</param>
        /// <returns></returns>
        public static T Spawn<T>(string resourcePath, Transform parent) where T : Component
        {
            T prefab = Resources.Load<T>(resourcePath);
            return Spawn<T>(prefab, parent);
        }
        /// <summary>
        /// Spawn Generic Object from Resource Path
        /// In this case, Parent = null
        /// </summary>
        /// <typeparam name="T">Type of Object</typeparam>
        /// <param name="resourcePath">Resource Path</param>
        /// <param name="position">Local Positon</param>
        /// <returns></returns>
        public static T Spawn<T>(string resourcePath, Vector3 position) where T : Component
        {
            T prefab = Resources.Load<T>(resourcePath);
            return Spawn<T>(prefab, position);
        }
        /// <summary>
        /// Spawn Generic Object from Resource Path
        /// In this case, Parent = null
        /// </summary>
        /// <typeparam name="T">Type of Object</typeparam>
        /// <param name="resourcePath">Resource Path</param>
        /// <param name="rotation">Local Rotation</param>
        /// <returns></returns>
        public static T Spawn<T>(string resourcePath, Quaternion rotation) where T : Component
        {
            T prefab = Resources.Load<T>(resourcePath);
            return Spawn<T>(prefab, rotation);
        }
        /// <summary>
        /// Spawn Generic Object from Resource Path
        /// In this case, Parent = null
        /// </summary>
        /// <typeparam name="T">Type of Object</typeparam>
        /// <param name="resourcePath">Resource Path</param>
        /// <param name="position">Local Position</param>
        /// <param name="rotation">Local Rotation</param>
        /// <returns></returns>
        public static T Spawn<T>(string resourcePath, Vector3 position, Quaternion rotation) where T : Component
        {
            T prefab = Resources.Load<T>(resourcePath);
            return Spawn<T>(prefab, position, rotation);
        }
        /// <summary>
        /// Spawn Generic Object from Resource Path
        /// </summary>
        /// <typeparam name="T">Type of Object</typeparam>
        /// <param name="resourcePath">Resource Path</param>
        /// <param name="parent">Parent</param>
        /// <param name="position">Local Position</param>
        /// <returns></returns>
        public static T Spawn<T>(string resourcePath, Transform parent, Vector3 position) where T : Component
        {
            T prefab = Resources.Load<T>(resourcePath);
            return Spawn<T>(prefab, parent, position);
        }
        /// <summary>
        /// Spawn Generic Object from Resource Path
        /// </summary>
        /// <typeparam name="T">Type of Object</typeparam>
        /// <param name="resourcePath">Resource Path</param>
        /// <param name="parent">Parent</param>
        /// <param name="rotation">Local Rotation</param>
        /// <returns></returns>
        public static T Spawn<T>(string resourcePath, Transform parent, Quaternion rotation) where T : Component
        {
            T prefab = Resources.Load<T>(resourcePath);
            return Spawn<T>(prefab, parent, rotation);
        }
        /// <summary>
        /// Spawn Generic Object from Resource Path
        /// </summary>
        /// <typeparam name="T">Type of Object</typeparam>
        /// <param name="resourcePath">Resource Path</param>
        /// <param name="parent">Parent</param>
        /// <param name="position">Local Position</param>
        /// <param name="rotation">Local Rotation</param>
        /// <returns></returns>
        public static T Spawn<T>(string resourcePath, Transform parent, Vector3 position, Quaternion rotation) where T : Component
        {
            T prefab = Resources.Load<T>(resourcePath);
            return Spawn<T>(prefab, parent, position, rotation);
        }
        #endregion
        #endregion

        #region RECYCLE
        /// <summary>
        /// Recycle a GameObject by Key is Prefab (Saved Dictionary)
        /// </summary>
        /// <param name="go">GameObject to Recycle</param>
        /// <param name="prefab">Key</param>
        private static void Recycle(GameObject go, GameObject prefab)
        {
            // Add GameObject to pool:
            Instance._pooledObjects[prefab].Add(go);
            // Remove GameObject to Spawned Map:
            Instance._spawnedObjects.Remove(go);
            go.transform.SetParent(Instance.transform);
            go.SetActive(false);
        }
        /// <summary>
        /// Recycle a GameObject
        /// </summary>
        /// <param name="go">GameObject to Recycle</param>
        public static void Recycle(GameObject go)
        {
            GameObject prefab;
            // GameObject is Pooled Object => Recycle
            if (Instance._spawnedObjects.TryGetValue(go, out prefab))
            {
                Recycle(go, prefab);
            }
            // GameObject isn't Pooled Object => Destroy
            else
            {
                Destroy(go);
            }
        }
        /// <summary>
        /// Recycle a Generic Object
        /// </summary>
        /// <typeparam name="T">Type of Object</typeparam>
        /// <param name="go">GameObject to Recycle</param>
        public static void Recycle<T>(T go) where T : Component
        {
            Recycle(go.gameObject);
        }
        /// <summary>
        /// Recycle All Spawned GameObject from Prefab
        /// </summary>
        /// <param name="prefab">Key</param>
        public static void RecycleAll(GameObject prefab)
        {
            // Clear Current Temp:
            _tempList.Clear();
            // Get All GameObject is Spawned from prefab:
            foreach(var spawnedObject in Instance._spawnedObjects)
            {
                if(spawnedObject.Value == prefab)
                {
                    _tempList.Add(spawnedObject.Key);
                }
            }
            // Recycle Them:
            _tempList.ForEach(item => Recycle(item));
            // Clear Current Temp:
            _tempList.Clear();
        }
        /// <summary>
        /// Recycle All Generic Object with Key is Prefab
        /// </summary>
        /// <typeparam name="T">Type of GameObject</typeparam>
        /// <param name="prefab">Key</param>
        public static void RecycleAll<T>(T prefab) where T : Component
        {
            RecycleAll(prefab.gameObject);
        }
        /// <summary>
        /// Recycle All Spawned GameObject
        /// </summary>
        public static void RecycleAll()
        {
            // Clear Current Temp:
            _tempList.Clear();
            // Add All Spawned GameObject
            _tempList.AddRange(Instance._spawnedObjects.Keys);
            // Recycle Them:
            _tempList.ForEach(item => Recycle(item));
            // Clear Current Temp:
            _tempList.Clear();
        }
        #endregion

        #region CHECK
        /// <summary>
        /// Check: Has GameObject Spawned??
        /// </summary>
        /// <param name="prefab">Key</param>
        /// <returns>Is GameObject spawned</returns>
        public static bool IsSpawned(GameObject prefab) => Instance._spawnedObjects.ContainsKey(prefab);
        #endregion

        #region COUNT
        #region Pooled
        /// <summary>
        /// Count Pooled GameObject from Prefab
        /// </summary>
        /// <param name="prefab">Key</param>
        /// <returns>Total number of Pooled GameObject from Prefab</returns>
        public static int CountPooled(GameObject prefab)
        {
            List<GameObject> gameObjectList;
            return Instance._pooledObjects.TryGetValue(prefab, out gameObjectList) ? gameObjectList.Count : 0;
        }
        /// <summary>
        /// Count Pooled Generic Object from Prefab
        /// </summary>
        /// <typeparam name="T">Type of Object</typeparam>
        /// <param name="prefab">Key</param>
        /// <returns>Total number of Pooled Generic Object from Prefab</returns>
        public static int CountPooled<T>(T prefab) where T : Component => CountPooled(prefab.gameObject);
        /// <summary>
        /// Count All Pooled GameObject
        /// </summary>
        /// <returns></returns>
        public static int CountAllPooled()
        {
            int num = 0;
            foreach (var goList in Instance._pooledObjects.Values)
            {
                num += goList.Count;
            }
            return num;
        }
        #endregion

        #region Spawned
        /// <summary>
        /// Count Spawned GameObject from Prefab
        /// </summary>
        /// <param name="prefab">Key</param>
        /// <returns></returns>
        public static int CountSpawned(GameObject prefab)
        {
            int num = 0;
            foreach(GameObject go in Instance._spawnedObjects.Values)
            {
                if(prefab == go)
                {
                    ++num;
                }
            }
            return num;
        }
        /// <summary>
        /// Count Spawned Generic Object from Prefab
        /// </summary>
        /// <typeparam name="T">Type of Object</typeparam>
        /// <param name="prefab">Key</param>
        /// <returns></returns>
        public static int CountSpawned<T>(T prefab) where T : Component => CountSpawned(prefab.gameObject);
        #endregion
        #endregion

        #region GET
        #region Pooled
        /// <summary>
        /// Get Pooled GameObject List from Prefab
        /// </summary>
        /// <param name="prefab">Key</param>
        /// <returns>Return Pooled GameObjects</returns>
        public static List<GameObject> GetPooled(GameObject prefab)
        {
            List<GameObject> goList;
            if (Instance._pooledObjects.TryGetValue(prefab, out goList))
            {
                return goList;
            }
            return new List<GameObject>();
        }
        /// <summary>
        /// Get Pooled Generic Object List from Prefab
        /// </summary>
        /// <typeparam name="T">Type of Object</typeparam>
        /// <param name="prefab">Key</param>
        /// <returns>Return Pooled Generic Objects</returns>
        public static List<T> GetPooled<T>(T prefab) where T : Component
        {
            List<T> result = new List<T>();
            List<GameObject> goList;
            if (Instance._pooledObjects.TryGetValue(prefab.gameObject, out goList))
            {
                goList.ForEach(go => result.Add(go.GetComponent<T>()));
            }
            return result;
        }
        #endregion

        #region Spawned
        /// <summary>
        /// Get Spawned GameObject List from Prefab
        /// </summary>
        /// <param name="prefab">Key</param>
        /// <returns>Return Spawned GameObjects</returns>
        public static List<GameObject> GetSpawned(GameObject prefab)
        {
            List<GameObject> result = new List<GameObject>();
            foreach (var item in Instance._spawnedObjects)
            {
                if(prefab == item.Value)
                {
                    result.Add(item.Key);
                }
            }
            return result;
        }
        /// <summary>
        /// Get Spawned Generic Object List from Prefab
        /// </summary>
        /// <typeparam name="T">Type of Object</typeparam>
        /// <param name="prefab">Key</param>
        /// <returns>Return Spawned Generic Objects</returns>
        public static List<T> GetSpawned<T>(T prefab) where T : Component
        {
            List<T> result = new List<T>();
            foreach (var item in Instance._spawnedObjects)
            {
                if (prefab == item.Value)
                {
                    result.Add(item.Key.GetComponent<T>());
                }
            }
            return result;
        }
        #endregion
        #endregion

        #region DESTROY
        /// <summary>
        /// Destroy All Pooled GameObject from Prefab
        /// </summary>
        /// <param name="prefab">Key</param>
        public static void DestroyPooled(GameObject prefab)
        {
            List<GameObject> goList;
            if (!Instance._pooledObjects.TryGetValue(prefab, out goList))
            {
                return;
            }
            goList.ForEach(go => Destroy(go));
            goList.Clear();
        }
        /// <summary>
        /// Destroy All Pooled Generic Object from Prefab
        /// </summary>
        /// <typeparam name="T">Type of Object</typeparam>
        /// <param name="prefab">Key</param>
        public static void DestroyPooled<T>(T prefab) where T : Component => DestroyPooled(prefab.gameObject);
        /// <summary>
        /// Destroy all Spawned and Pooled Object from Prefab
        /// </summary>
        /// <param name="prefab">Key</param>
        public static void DestroyAll(GameObject prefab)
        {
            RecycleAll(prefab);
            DestroyPooled(prefab);
        }
        /// <summary>
        /// Destroy all Spawned and Pooled Object from Prefab
        /// </summary>
        /// <param name="prefab">Key</param>
        public static void DestroyAll<T>(T prefab) where T : Component => DestroyAll(prefab.gameObject);
        #endregion
    }
}

