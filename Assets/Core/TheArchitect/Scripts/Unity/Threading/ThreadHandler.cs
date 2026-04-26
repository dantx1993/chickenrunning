using System;
using System.Collections;

using UnityEngine;

namespace TheArchitect.Unity.Threading
{
    public class ThreadHandler : BaseSingleton<ThreadHandler>
    {
        private IThread _thread;

        protected override void Init() => _thread = (IThread)new UnityThread();

        public void QueueOnMainThread(Action action) => Instance._thread.QueueOnMainThread(action);

        public void QueueOnMainThread(Action action, float delayTime) => Instance._thread.QueueOnMainThread(action, delayTime);

        public Coroutine RunCoroutine(IEnumerator method) => Instance._thread.RunCoroutine(method);

        public void StopRunning(Coroutine coroutine) => Instance._thread.StopRunning(coroutine);

        public void StopRunning(IEnumerator routine) => Instance._thread.StopRunning(routine);

        public void RunAsync(Action a, Func<bool> waitWhile = null) => Instance._thread.RunAsync(a, waitWhile);
    }
}