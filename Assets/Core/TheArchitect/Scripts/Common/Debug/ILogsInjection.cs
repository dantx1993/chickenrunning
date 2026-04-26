namespace TheArchitect.Common.Injection
{
    public interface ILogsInjection : IInjection
    {
        bool IsDisable { get; set; }

        void Info(object message, int frame = 0);

        void Warning(object message, int frame = 0);

        void Error(object message, int frame = 0);

        void Exception(System.Exception e, int frame = 0);
    }
}
