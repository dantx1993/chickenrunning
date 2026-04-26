namespace TheArchitect.Unity.Network
{
    public interface IServerMode
    {
        int Port { get; }

        string Domain { get; }

        string GetBaseUrl();

        string GetBaseUrl(string api);

        object GetExtraInfo(string key);

        Protocols Protocol { get; }
    }
}