namespace TheArchitect.Unity.Network.Http
{
    public interface IHttp : INetwork
    {
        void Init(IServerMode serverMode);
        void Request(IHttpRequest request);
    }
}