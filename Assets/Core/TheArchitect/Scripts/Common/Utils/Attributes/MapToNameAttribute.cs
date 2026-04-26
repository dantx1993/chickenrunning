using System;

namespace TheArchitect.Attributes
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
    public class MapToNameAttribute : Attribute
    {
        public int Index { get; set; }

        public string Name { get; set; }

        public MapToNameAttribute(int index) => this.Index = index;

        public MapToNameAttribute(string name) => this.Name = name;
    }
}
