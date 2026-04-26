using System;

using TheArchitect.Common.Injection;

namespace TheArchitect
{
    public static class Log
    {
        private static bool _isDisable;

        private static ILogsInjection LogRef => TheArchitectInjection.Log;

        public static bool IsDisable
        {
            get => LogRef != null ? LogRef.IsDisable : _isDisable;
            set
            {
                if (LogRef != null)
                    LogRef.IsDisable = value;
                else
                    _isDisable = value;
            }
        }

        public static void Info(object message, int frame = 0)
        {
            if (IsDisable)
                return;
            if (LogRef != null)
                LogRef.Info(message, frame);
            else
                Console.WriteLine(message.ToString());
        }

        public static void Warning(object message, int frame = 0)
        {
            if (IsDisable)
                return;
            if (LogRef != null)
                LogRef.Warning(message, frame);
            else
                Console.WriteLine(message.ToString());
        }

        public static void Error(object message, int frame = 0)
        {
            if (IsDisable)
                return;
            if (LogRef != null)
                LogRef.Error(message, frame);
            else
                Console.WriteLine(message.ToString());
        }

        public static void Exception(System.Exception e, int frame = 0)
        {
            if (IsDisable)
                return;
            if (LogRef != null)
                LogRef.Exception(e, frame);
            else
                Console.WriteLine(e.ToString());
        }
    }
}
