using TheArchitect.Common.Injection;

namespace TheArchitect.Unity.Injection
{
    public interface IAfterSceneLoadServiceInjection : IInjection
    {
        void OnServiceInit();
    }
}
