namespace TheArchitect.Unity.Network.Http
{
    public delegate void DelegateHttpCallback<T>(HttpResult error, T data) where T : IDataModel;
}
