using System;

namespace TheArchitect.Attributes
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
    public class TheArchitectNonSerializedAttribute : Attribute
    {
    }
}
