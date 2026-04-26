using TheArchitect.Common.Injection;
using UnityEngine;

namespace TheArchitect.Unity.Injection
{
    public class UnityLogInjection : ILogsInjection
    {
        public bool IsDisable { get; set; }

        public void Error(object message, int frame = 0) => Debug.LogError(message);

        public void Exception(System.Exception e, int frame = 0) => Debug.LogException(e);

        public void Info(object message, int frame = 0) => Debug.Log(message);

        public void Warning(object message, int frame = 0) => Debug.LogWarning(message);
    }
}
