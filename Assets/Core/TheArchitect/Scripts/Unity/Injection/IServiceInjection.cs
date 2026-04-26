using TheArchitect.Common.Injection;

namespace TheArchitect.Unity.Injection
{
    public interface IServiceInjection : IInjection
    {
        void OnServiceInit();
    }
}