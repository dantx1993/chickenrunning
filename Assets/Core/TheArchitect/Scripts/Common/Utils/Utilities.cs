using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

namespace TheArchitect.Utils
{
    public static class Utilities
    {
        public static bool IsRuntimeDotNetFramework => RuntimeInformation.FrameworkDescription.ToUpper().StartsWith(".NET FRAMEWORK");

        public static bool IsRuntimeDotNetCore => RuntimeInformation.FrameworkDescription.ToUpper().StartsWith(".NET CORE");

        public static TimeSpan Benchmark(Action action)
        {
            if (action == null)
                throw new ArgumentNullException(nameof(action));
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();
            action();
            stopwatch.Stop();
            return stopwatch.Elapsed;
        }

        public static TimeSpan ExecutionTime(Action a)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            a();
            stopwatch.Stop();
            return stopwatch.Elapsed;
        }

        public static void TestExecutionTime(string printText, Action a)
        {
            TimeSpan timeSpan = Utilities.ExecutionTime(a);
            Log.Info(string.Format("{0}, Spent: {1}ms", printText, timeSpan.TotalMilliseconds));
        }

        public static string SizeSuffix(long value, int decimalPlaces = 1) => FileUtils.SizeSuffix(value, decimalPlaces);

        public static string GetMethodTrace(int nextFrame = 0)
        {
            StringBuilder stringBuilder = new StringBuilder();
            for (int index = 2; index <= 10; ++index)
            {
                try
                {
                    stringBuilder.Append(GetMethodContextName(new StackTrace().GetFrame(index + nextFrame).GetMethod())).Append(Environment.NewLine);
                }
                catch
                {
                    break;
                }
            }
            return stringBuilder.ToString();
        }

        public static string GetMethodContext(int nextFrame = 0) => GetMethodContextName(new StackTrace().GetFrame(2 + nextFrame).GetMethod());

        private static string GetMethodContextName(MethodBase method)
        {
            if (!method.DeclaringType.GetInterfaces().Any(i => i == typeof(IAsyncStateMachine)))
                return string.Format("{0}.{1}({2})", method.ReflectedType.FullName, method.Name, string.Join(",", method.GetParameters().Select(o => string.Format("{0} {1}", o.ParameterType, o.Name)).ToArray()));
            Type generatedType = method.DeclaringType;
            MethodInfo methodInfo = generatedType.DeclaringType.GetMethods(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic).Single(m => m.GetCustomAttribute<AsyncStateMachineAttribute>()?.StateMachineType == generatedType);
            return string.Format("{0}.{1}({2})", methodInfo.ReflectedType.FullName, methodInfo.Name, string.Join(",", methodInfo.GetParameters().Select(o => string.Format("{0} {1}", o.ParameterType, o.Name)).ToArray()));
        }

        public static void Retry(
          Action action,
          int retryInterval = 5000,
          int maxAttempts = 3,
          Action<Exception, int> onError = null)
        {
            if (action == null)
                throw new ArgumentNullException(nameof(action));
            if (maxAttempts < 1)
                throw new ArgumentException("Must be at least one attempt to call action", nameof(maxAttempts));
            if (retryInterval < 0)
                throw new ArgumentException("Interval between attempts must be non negative", nameof(retryInterval));
            int num = 1;
            List<Exception> innerExceptions = new List<Exception>();
            while (true)
            {
                try
                {
                    action();
                    break;
                }
                catch (Exception ex)
                {
                    onError?.Invoke(ex, num);
                    innerExceptions.Add(ex);
                    ++num;
                    if (num > maxAttempts)
                        throw new AggregateException((IEnumerable<Exception>)innerExceptions);
                    Thread.Sleep(retryInterval);
                }
            }
        }

        public static T Retry<T>(
          Func<T> func,
          int retryInterval = 5000,
          int maxAttempts = 3,
          Action<Exception, int> onError = null)
        {
            if (func == null)
                throw new ArgumentNullException(nameof(func));
            if (maxAttempts < 1)
                throw new ArgumentException("Must be at least one attempt to call action", nameof(maxAttempts));
            if (retryInterval < 0)
                throw new ArgumentException("Interval between attempts must be non negative", nameof(retryInterval));
            int num = 1;
            List<Exception> innerExceptions = new List<Exception>();
            while (true)
            {
                try
                {
                    return func();
                }
                catch (Exception ex)
                {
                    onError?.Invoke(ex, num);
                    innerExceptions.Add(ex);
                    ++num;
                    if (num > maxAttempts)
                        throw new AggregateException((IEnumerable<Exception>)innerExceptions);
                    Thread.Sleep(retryInterval);
                }
            }
        }
    }
}
