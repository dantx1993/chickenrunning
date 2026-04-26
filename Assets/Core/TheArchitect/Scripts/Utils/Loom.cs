using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

using UniRx;

using UnityEngine;

namespace TheArchitect.Unity.Utils
{
    public class Loom : MonoBehaviour
    {
        private const string OBJECT_NAME = "Thread Dispatcher - Loom";
        private static int MAX_THREADS = 8;
        private const int MAX_THREAD_SLEEP = 10;
        private static int _numThreads;
        private static bool initialized;
        private readonly List<Action> _actions = new List<Action>();
        private readonly List<Action> _currentActions = new List<Action>();
        private readonly List<DelayedQueueItem> _delayed = new List<Loom.DelayedQueueItem>();
        private readonly List<DelayedQueueItem> _currentDelayed = new List<Loom.DelayedQueueItem>();
        private static bool _isSupportThread = true;
        private static bool _isDestroyed = false;
        private static Loom _current;

        public static Loom Current
        {
            get
            {
                Initialize();
                return _current;
            }
        }

        private void Awake()
        {
            _current = this;
            initialized = true;
            this.gameObject.isStatic = true;
            this.gameObject.hideFlags = (HideFlags)61;
            DontDestroyOnLoad(this.gameObject);
            int workerThreads;
            ThreadPool.GetMaxThreads(out workerThreads, out int _);
            Loom.MAX_THREADS = Mathf.Clamp(workerThreads / 2, 16, 800);
            Loom._isSupportThread = TheArchitectAppication.Setting.Platform != EPlatform.WebGL;
            Observable.EveryUpdate().TakeUntilDestroy(this.gameObject).Subscribe(tick => this.OnUpdate());
        }

        public static void Initialize()
        {
            if (initialized || _isDestroyed)
                return;
            initialized = true;
            _current = new GameObject("Thread Dispatcher - Loom").AddComponent<Loom>();
        }

        public static void QueueOnMainThread(Action action) => QueueOnMainThread(action, 0.0f);

        public static void QueueOnMainThread(Action action, float time)
        {
            if (time != 0.0f)
            {
                lock (Current._delayed)
                    Current._delayed.Add(new DelayedQueueItem()
                    {
                        time = Time.time + time,
                        action = action
                    });
            }
            else
            {
                lock (Current._actions)
                    Current._actions.Add(action);
            }
        }

        public static void RunAsync(Action action, Func<bool> waitWhile = null)
        {
            if (waitWhile == null)
            {
                if (!_isSupportThread)
                    ModuleHandler.Thread.RunCoroutine(Current.SafeThread(() => false, action));
                else
                    Loom.Current.RunAsync(action);
            }
            else if (!_isSupportThread)
                ModuleHandler.Thread.RunCoroutine(Current.SafeThread(waitWhile, action));
            else
                Current.RunAsync(() =>
                {
                    while (waitWhile())
                    {
                        Thread.Sleep(10);
                        if (_current == null)
                            break;
                    }
                    action?.Invoke();
                });
        }

        private IEnumerator SafeThread(Func<bool> waitCondition, Action action)
        {
            yield return new WaitWhile(waitCondition);
            QueueOnMainThread(action);
        }

        private void RunAsync(Action a)
        {
            while (_numThreads >= MAX_THREADS)
                Thread.Sleep(10);
            Interlocked.Increment(ref _numThreads);
            ThreadPool.QueueUserWorkItem(new WaitCallback(Loom.RunAction), a);
        }

        private static void RunAction(object action)
        {
            try
            {
                ((Action)action)?.Invoke();
            }
            catch
            {
            }
            finally
            {
                Interlocked.Decrement(ref _numThreads);
            }
        }

        private void OnDestroy()
        {
            if (_current != this)
                return;
            initialized = false;
            _current = null;
            _isDestroyed = true;
        }

        private void OnUpdate()
        {
            lock (_actions)
            {
                _currentActions.Clear();
                _currentActions.AddRange((IEnumerable<Action>)this._actions);
                _actions.Clear();
            }
            foreach (Action currentAction in _currentActions)
                currentAction();
            lock (_delayed)
            {
                _currentDelayed.Clear();
                _currentDelayed.AddRange(_delayed.Where(d => (double)d.time <= (double)Time.time));
                foreach (Loom.DelayedQueueItem delayedQueueItem in this._currentDelayed)
                    _delayed.Remove(delayedQueueItem);
            }
            foreach (DelayedQueueItem delayedQueueItem in _currentDelayed)
                delayedQueueItem.action();
        }

        public static Coroutine RunCoroutine(IEnumerator method) => Current.StartCoroutine(_current.RunIEnumerator(method));

        public static void StopRunning(Coroutine coroutine) => Current.StopCoroutine(coroutine);

        public static void StopRunning(IEnumerator routine) => Current.StopCoroutine(routine);

        private IEnumerator RunIEnumerator(IEnumerator method)
        {
            while (method.MoveNext())
                yield return method.Current;
        }

        public struct DelayedQueueItem
        {
            public float time;
            public Action action;
        }
    }
}
