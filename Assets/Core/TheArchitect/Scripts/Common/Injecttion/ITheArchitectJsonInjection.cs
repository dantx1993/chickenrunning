using TheArchitect.Json;
using System;
using System.Collections.Generic;

namespace TheArchitect.Common.Injection
{
    public interface ITheArchitectJsonInjection : IInjection
    {
        bool TryGetPropType(Type t, out JsonInfoType dType);

        bool TryGetValue<T>(Dictionary<string, object> nodeObject, out T value);

        object ConvertData(Dictionary<string, object> nodeObject, JsonInfoType type);
    }
}
