using System.Collections.Generic;

namespace TheArchitect.Unity.Network.Http
{
    public delegate void DelegateHttpCallbackList<T>(HttpResult error, List<T> data) where T : IDataModel;
}
