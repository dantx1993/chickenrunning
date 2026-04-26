using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TheArchitect.Unity
{
    public static class ObjectPoolExtensions
    {
        #region INITIALIZE
        /// <summary>
        /// Create Pool with initialSize = 0
        /// </summary>
        /// <param name="prefab">prefab</param>
        public static void CreatePool(this GameObject prefab) => ObjectPool.CreatePool(prefab, 0);
        /// <summary>
        /// Create Pool
        /// </summary>
        /// <param name="prefab">prefab</param>
        /// <param name="initialPoolSize">initial size of pool</param>
        public static void CreatePool(this GameObject prefab, int initialPoolSize) => ObjectPool.CreatePool(prefab, initialPoolSize);
        /// <summary>
        /// Create Pool in generic with initialSize = 0
        /// </summary>
        /// <typeparam name="T">Type of prefab</typeparam>
        /// <param name="prefab">prefab</param>
        public static void CreatePool<T>(this T prefab) where T : Component => ObjectPool.CreatePool<T>(prefab, 0);
        /// <summary>
        /// Create Pool in generic
        /// </summary>
        /// <typeparam name="T">Type of prefab</typeparam>
        /// <param name="prefab">prefab</param>
        /// <param name="initialPoolSize">initial size of pool</param>
        public static void CreatePool<T>(this T prefab, int initialPoolSize) where T : Component => ObjectPool.CreatePool<T>(prefab, initialPoolSize);
        #endregion

        #region SPAWN
        #region Spawn GameObject by Prefab
        /// <summary>
        /// Spawn GameObject By Prefab
        /// </summary>
        /// <param name="prefab">Prefab</param>
        /// <returns>Return Spawned GameObject</returns>
        public static GameObject Spawn(this GameObject prefab) => ObjectPool.Spawn(prefab);
        /// <summary>
        /// Spawn GameObject By Prefab
        /// </summary>
        /// <param name="prefab">Prefab</param>
        /// <param name="parent">Parent</param>
        /// <returns>Return Spawned GameObject</returns>
        public static GameObject Spawn(this GameObject prefab, Transform parent) => ObjectPool.Spawn(prefab, parent);
        /// <summary>
        /// Spawn GameObject By Prefab
        /// </summary>
        /// <param name="prefab">Prefab</param>
        /// <param name="position">Local Position</param>
        /// <returns>Return Spawned GameObject</returns>
        public static GameObject Spawn(this GameObject prefab, Vector3 position) => ObjectPool.Spawn(prefab, position);
        /// <summary>
        /// Spawn GameObject By Prefab
        /// In this case, Parent = null
        /// </summary>
        /// <param name="prefab">Prefab</param>
        /// <param name="rotation">Local Rotation</param>
        /// <returns>Return Spawned GameObject</returns>
        public static GameObject Spawn(this GameObject prefab, Quaternion rotation) => ObjectPool.Spawn(prefab, rotation);
        /// <summary>
        /// Spawn GameObject By Prefab
        /// In this case, Parent = null
        /// </summary>
        /// <param name="prefab">Prefab</param>
        /// <param name="position">Local Position</param>
        /// <param name="rotation">Local Rotation</param>
        /// <returns>Return Spawned GameObject</returns>
        public static GameObject Spawn(this GameObject prefab, Vector3 position, Quaternion rotation) => ObjectPool.Spawn(prefab, position, rotation);
        /// <summary>
        /// Spawn GameObject By Prefab
        /// </summary>
        /// <param name="prefab">Prefab</param>
        /// <param name="parent">Parent</param>
        /// <param name="position">Local Positon</param>
        /// <returns>Return Spawned GameObject</returns>
        public static GameObject Spawn(this GameObject prefab, Transform parent, Vector3 position) => ObjectPool.Spawn(prefab, parent, position);
        /// <summary>
        /// Spawn GameObject By Prefab
        /// </summary>
        /// <param name="prefab">Prefab</param>
        /// <param name="parent">Parent</param>
        /// <param name="rotation">Local Rotation</param>
        /// <returns>Return Spawned GameObject</returns>
        public static GameObject Spawn(this GameObject prefab, Transform parent, Quaternion rotation) => ObjectPool.Spawn(prefab, parent, rotation);
        /// <summary>
        /// Spawn GameObject By Prefab
        /// </summary>
        /// <param name="prefab">Prefab</param>
        /// <param name="parent">Parent</param>
        /// <param name="position">Local Position</param>
        /// <param name="rotation">Local Rotation</param>
        /// <returns>Return Spawned GameObject</returns>
        public static GameObject Spawn(this GameObject prefab, Transform parent, Vector3 position, Quaternion rotation) => ObjectPool.Spawn(prefab, parent, position, rotation);
        #endregion

        #region Spawn Generic Object by Prefab
        /// <summary>
        /// Spawn Generic Object by Prefab
        /// </summary>
        /// <typeparam name="T">Type of Prefab</typeparam>
        /// <param name="prefab">Prefab</param>
        /// <returns>Return Spawned Generic Object</returns>
        public static T Spawn<T>(this T prefab) where T : Component => ObjectPool.Spawn<T>(prefab);
        /// <summary>
        /// Spawn Generic Object by Prefab
        /// </summary>
        /// <typeparam name="T">Type of Prefab</typeparam>
        /// <param name="prefab">Prefab</param>
        /// <param name="parent">Parent</param>
        /// <returns>Return Spawned Generic Object</returns>
        public static T Spawn<T>(this T prefab, Transform parent) where T : Component => ObjectPool.Spawn<T>(prefab, parent);
        /// <summary>
        /// Spawn Generic Object by Prefab
        /// </summary>
        /// <typeparam name="T">Type of Prefab</typeparam>
        /// <param name="prefab">Prefab</param>
        /// <param name="position">Local Position</param>
        /// <returns>Return Spawned Generic Object</returns>
        public static T Spawn<T>(this T prefab, Vector3 position) where T : Component => ObjectPool.Spawn<T>(prefab, position);
        /// <summary>
        /// Spawn Generic Object by Prefab
        /// </summary>
        /// <typeparam name="T">Type of Prefab</typeparam>
        /// <param name="prefab">Prefab</param>
        /// <param name="rotation">Local Rotation</param>
        /// <returns>Return Spawned Generic Object</returns>
        public static T Spawn<T>(this T prefab, Quaternion rotation) where T : Component => ObjectPool.Spawn<T>(prefab, rotation);
        /// <summary>
        /// Spawn Generic Object by Prefab
        /// </summary>
        /// <typeparam name="T">Type of Prefab</typeparam>
        /// <param name="prefab">Prefab</param>
        /// <param name="position">Local Position</param>
        /// <param name="rotation">Local Rotation</param>
        /// <returns>Return Spawned Generic Object</returns>
        public static T Spawn<T>(this T prefab, Vector3 position, Quaternion rotation) where T : Component => ObjectPool.Spawn<T>(prefab, position, rotation);
        /// <summary>
        /// Spawn Generic Object by Prefab
        /// </summary>
        /// <typeparam name="T">Type of Prefab</typeparam>
        /// <param name="prefab">Prefab</param>
        /// <param name="parent">Parent</param>
        /// <param name="position">Local Position</param>
        /// <returns>Return Spawned Generic Object</returns>
        public static T Spawn<T>(this T prefab, Transform parent, Vector3 position) where T : Component => ObjectPool.Spawn<T>(prefab, parent, position);
        /// <summary>
        /// Spawn Generic Object by Prefab
        /// </summary>
        /// <typeparam name="T">Type of Prefab</typeparam>
        /// <param name="prefab">Prefab</param>
        /// <param name="parent">Parent</param>
        /// <param name="rotation">Local Ratation</param>
        /// <returns>Return Spawned Generic Object</returns>
        public static T Spawn<T>(this T prefab, Transform parent, Quaternion rotation) where T : Component => ObjectPool.Spawn<T>(prefab, parent, rotation);
        /// <summary>
        /// Spawn Generic Object by Prefab
        /// </summary>
        /// <typeparam name="T">Type of Prefab</typeparam>
        /// <param name="prefab">Prefab</param>
        /// <param name="parent">Parent</param>
        /// <param name="position">Local Position</param>
        /// <param name="rotation">Local Rotation</param>
        /// <returns>Return Spawned Generic Object</returns>
        public static T Spawn<T>(this T prefab, Transform parent, Vector3 position, Quaternion rotation) where T : Component => ObjectPool.Spawn<T>(prefab, parent, position, rotation);
        #endregion
        #endregion

        #region RECYCLE
        /// <summary>
        /// Recycle a GameObject
        /// </summary>
        /// <param name="go">GameObject to Recycle</param>
        public static void Recycle(this GameObject obj) => ObjectPool.Recycle(obj);
        /// <summary>
        /// Recycle a Generic Object
        /// </summary>
        /// <typeparam name="T">Type of Object</typeparam>
        /// <param name="go">GameObject to Recycle</param>
        public static void Recycle<T>(this T obj) where T : Component => ObjectPool.Recycle<T>(obj);
        /// <summary>
        /// Recycle All Spawned GameObject from Prefab
        /// </summary>
        /// <param name="prefab">Key</param>
        public static void RecycleAll(this GameObject prefab) => ObjectPool.RecycleAll(prefab);
        /// <summary>
        /// Recycle All Generic Object with Key is Prefab
        /// </summary>
        /// <typeparam name="T">Type of GameObject</typeparam>
        /// <param name="prefab">Key</param>

        public static void RecycleAll<T>(this T prefab) where T : Component => ObjectPool.RecycleAll<T>(prefab);
        #endregion

        #region CHECK
        /// <summary>
        /// Check: Has GameObject Spawned??
        /// </summary>
        /// <param name="prefab">Key</param>
        /// <returns>Is GameObject spawned</returns>
        public static bool IsSpawned(this GameObject prefab) => ObjectPool.IsSpawned(prefab);
        /// <summary>
        /// Check: Has GameObject Spawned??
        /// </summary>
        /// <typeparam name="T">Type of Object</typeparam>
        /// <param name="prefab">Key</param>
        /// <returns></returns>
        public static bool IsSpawned<T>(this T prefab) where T : Component => ObjectPool.IsSpawned(prefab.gameObject);
        #endregion

        #region COUNT
        #region Pooled
        /// <summary>
        /// Count Pooled GameObject from Prefab
        /// </summary>
        /// <param name="prefab">Key</param>
        /// <returns>Total number of Pooled GameObject from Prefab</returns>
        public static int CountPooled(this GameObject prefab) => ObjectPool.CountPooled(prefab);
        /// <summary>
        /// Count Pooled Generic Object from Prefab
        /// </summary>
        /// <typeparam name="T">Type of Object</typeparam>
        /// <param name="prefab">Key</param>
        /// <returns>Total number of Pooled Generic Object from Prefab</returns>
        public static int CountPooled<T>(this T prefab) where T : Component => ObjectPool.CountPooled<T>(prefab);
        #endregion
        #region Spawned
        /// <summary>
        /// Count Spawned GameObject from Prefab
        /// </summary>
        /// <param name="prefab">Key</param>
        /// <returns></returns>
        public static int CountSpawned(this GameObject prefab) => ObjectPool.CountSpawned(prefab);
        /// <summary>
        /// Count Spawned Generic Object from Prefab
        /// </summary>
        /// <typeparam name="T">Type of Object</typeparam>
        /// <param name="prefab">Key</param>
        /// <returns></returns>
        public static int CountSpawned<T>(this T prefab) where T : Component => ObjectPool.CountSpawned<T>(prefab);
        #endregion
        #endregion

        #region GET
        #region Pooled
        /// <summary>
        /// Get Pooled GameObject List from Prefab
        /// </summary>
        /// <param name="prefab">Key</param>
        /// <returns></returns>
        public static List<GameObject> GetPooled(this GameObject prefab) => ObjectPool.GetPooled(prefab);
        /// <summary>
        /// Get Pooled Generic Object List from Prefab
        /// </summary>
        /// <typeparam name="T">Type of Object</typeparam>
        /// <param name="prefab">Key</param>
        /// <returns>Return Pooled Generic Objects</returns>
        public static List<T> GetPooled<T>(this T prefab) where T : Component => ObjectPool.GetPooled<T>(prefab);
        #endregion
        #region Spawned
        /// <summary>
        /// Get Spawned GameObject List from Prefab
        /// </summary>
        /// <param name="prefab">Key</param>
        /// <returns>Return Spawned GameObjects</returns>
        public static List<GameObject> GetSpawned(this GameObject prefab) => ObjectPool.GetSpawned(prefab);
        /// <summary>
        /// Get Spawned Generic Object List from Prefab
        /// </summary>
        /// <typeparam name="T">Type of Object</typeparam>
        /// <param name="prefab">Key</param>
        /// <returns>Return Spawned Generic Objects</returns>
        public static List<T> GetSpawned<T>(this T prefab) where T : Component => ObjectPool.GetSpawned<T>(prefab);
        #endregion
        #endregion

        #region DESTROY
        /// <summary>
        /// Destroy All Pooled GameObject from Prefab
        /// </summary>
        /// <param name="prefab">Key</param>
        public static void DestroyPooled(this GameObject prefab) => ObjectPool.DestroyPooled(prefab);
        /// <summary>
        /// Destroy All Pooled Generic Object from Prefab
        /// </summary>
        /// <typeparam name="T">Type of Object</typeparam>
        /// <param name="prefab">Key</param>
        public static void DestroyPooled<T>(this T prefab) where T : Component => ObjectPool.DestroyPooled(prefab.gameObject);
        /// <summary>
        /// Destroy all Spawned and Pooled Object from Prefab
        /// </summary>
        /// <param name="prefab">Key</param>
        public static void DestroyAll(this GameObject prefab) => ObjectPool.DestroyAll(prefab);
        /// <summary>
        /// Destroy all Spawned and Pooled Object from Prefab
        /// </summary>
        /// <param name="prefab">Key</param>
        public static void DestroyAll<T>(this T prefab) where T : Component => ObjectPool.DestroyAll(prefab.gameObject);
        #endregion
    }

}
