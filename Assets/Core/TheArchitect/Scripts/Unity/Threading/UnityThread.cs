using System;
using System.Collections;

using TheArchitect.Unity.Utils;

using UnityEngine;

namespace TheArchitect.Unity.Threading
{
    public class UnityThread : IThread
    {
        public void QueueOnMainThread(Action action) => Loom.QueueOnMainThread(action);

        public void QueueOnMainThread(Action action, float time) => Loom.QueueOnMainThread(action, time);

        public void RunAsync(Action a, Func<bool> waitWhile = null) => Loom.RunAsync(a, waitWhile);

        public Coroutine RunCoroutine(IEnumerator method) => Loom.RunCoroutine(method);

        public void StopRunning(Coroutine coroutine) => Loom.StopRunning(coroutine);

        public void StopRunning(IEnumerator routine) => Loom.StopRunning(routine);
    }
}