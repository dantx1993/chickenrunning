namespace TheArchitect.Common.Injection
{
    public class TheArchitectInjection
    {
        private static IConfigInjection _config;
        private static ILogsInjection _log;
        private static ITheArchitectJsonInjection _json;

        public static IConfigInjection Configuration
        {
            get
            {
                _config ??= ServiceProvider.CreateInjection<IConfigInjection>();
                return _config;
            }
        }
        public static ILogsInjection Log
        {
            get
            {
                _log ??= ServiceProvider.CreateInjection<ILogsInjection>();
                return _log;
            }
        }
        public static ITheArchitectJsonInjection Json
        {
            get
            {
                _json ??= ServiceProvider.CreateInjection<ITheArchitectJsonInjection>();
                return _json;
            }
        }
    }
}
