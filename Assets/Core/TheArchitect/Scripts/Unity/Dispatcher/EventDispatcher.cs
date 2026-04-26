using TheArchitect.Unity.Network.Http;
using System;

namespace TheArchitect.Unity
{
    public class EventDispatcher
    {
        private Action<string, string> _onChangeScene;
        private Action<HttpResult> _onHttpError;

        public event Action<string, string> OnChangeScene
        {
            add => _onChangeScene += value;
            remove => _onChangeScene -= value;
        }

        public void SetChangeScene(string fromScene, string toScene)
        {
            if (_onChangeScene == null)
                return;
            _onChangeScene(fromScene, toScene);
        }

        public event Action<HttpResult> OnHttpError
        {
            add => _onHttpError += value;
            remove => _onHttpError -= value;
        }

        internal void SetHttpError(HttpResult error)
        {
            _onHttpError?.Invoke(error);
        }
    }
}
