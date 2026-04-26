using TheArchitect.Unity.Network;

namespace TheArchitect.Unity
{
    public interface ITheArchitechClientSettings
    {
        bool IsDebug { get; set; }

        EPlatform Platform { get; }

        IServerMode ServerModeHttp { get; set; }

        IServerMode ServerModeSocket { get; set; }

        string UniqueDeviceIdentification { get; }

        string CachePath { get; }

        ENetworkDataType NetworkDataState { get; }

        int[] RectScreen { get; set; }

        void Init();
    }
}
