namespace TheArchitect.Json
{
    public struct JsonMetadata
    {
        public System.Type Pt;
        public System.Type Bt;
        public System.Type ChangeType;
        public GenericSetter Setter;
        public GenericGetter Getter;
        public System.Type[] GenericTypes;
        public string Name;
        public JsonInfoType Type;
        public bool CanWrite;
        public bool IsClass;
        public bool IsValueType;
        public bool IsGenericType;
        public bool IsStruct;
        public bool IsInterface;
    }
}
