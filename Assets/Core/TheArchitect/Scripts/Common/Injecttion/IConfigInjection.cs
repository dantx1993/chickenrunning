using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TheArchitect.Common.Injection
{
    public interface IConfigInjection : IInjection
    {
        string CachePath { get; }
        bool EnableVerboseLog { get; }
    }
}
