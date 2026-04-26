using System;
using System.Collections;

using UnityEngine;

namespace TheArchitect.Unity.Threading
{
    public interface IThread
    {
        void QueueOnMainThread(Action action);

        void QueueOnMainThread(Action action, float time);

        void RunAsync(Action a, Func<bool> waitWhile = null);

        Coroutine RunCoroutine(IEnumerator method);

        void StopRunning(Coroutine coroutine);

        void StopRunning(IEnumerator routine);
    }
}