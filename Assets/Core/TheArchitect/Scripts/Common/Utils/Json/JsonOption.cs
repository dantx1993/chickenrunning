using System;
using System.Collections.Generic;
using TheArchitect.Attributes;

namespace TheArchitect.Json
{
    public class JsonOption
    {
        public static readonly JsonOption Default = new JsonOption();
        public readonly List<Type> IgnoreAttributes = new List<Type>()
        {
        typeof (NonSerializedAttribute),
        typeof (TheArchitectNonSerializedAttribute)
        };

        public bool UseUnicode { get; set; } = true;

        public byte MaxDepth { get; set; } = 20;

        public bool InlineCircularReferences { get; set; } = true;

        public bool IsIncludeField { get; set; } = true;

        public bool IsIncludeProperty { get; set; } = true;

        public bool ShowReadOnlyProperties { get; set; } = false;

        public JsonOption IgnoreField
        {
            get
            {
                IsIncludeField = false;
                return this;
            }
        }

        public JsonOption IgnoreProperty
        {
            get
            {
                IsIncludeProperty = false;
                return this;
            }
        }
    }
}
