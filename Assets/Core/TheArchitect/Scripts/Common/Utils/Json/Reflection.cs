using TheArchitect.Model.Safe;
using TheArchitect.Utils;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using TheArchitect.Common.Injection;

namespace TheArchitect.Json
{
    internal sealed class Reflection
    {
        private static readonly Reflection instance = new Reflection();
        private SafeDictionary<Type, string> _tyname = new SafeDictionary<Type, string>(10);
        private SafeDictionary<string, Type> _typecache = new SafeDictionary<string, Type>(10);
        private SafeDictionary<Type, CreateObject> _constrcache = new SafeDictionary<Type, CreateObject>(10);
        private SafeDictionary<Type, CreateList> _conlistcache = new SafeDictionary<Type, CreateList>(10);
        private SafeDictionary<Type, Getters[]> _getterscache = new SafeDictionary<Type, Getters[]>(10);
        private SafeDictionary<string, Dictionary<string, JsonMetadata>> _propertycache = new SafeDictionary<string, Dictionary<string, JsonMetadata>>(10);
        private SafeDictionary<Type, Type[]> _genericTypes = new SafeDictionary<Type, Type[]>(10);
        private SafeDictionary<Type, Type> _genericTypeDef = new SafeDictionary<Type, Type>(10);
        private static SafeDictionary<short, OpCode> _opCodes;
        private const BindingFlags Bf = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public;
        internal readonly SafeDictionary<Type, Serialize> CustomSerializer = new SafeDictionary<Type, Serialize>();
        private readonly SafeDictionary<Type, Deserialize> _customDeserializer = new SafeDictionary<Type, Deserialize>();
        private static readonly char[] RemovedCharacters = new char[1]
        {
            '-'
        };

        private Reflection()
        {
        }

        public static Reflection Instance => instance;

        internal object CreateCustom(string v, Type type)
        {
            _customDeserializer.TryGetValue(type, out Deserialize deserialize);
            return deserialize(v);
        }

        internal void RegisterCustomType(Type type, Serialize serializer, Deserialize deserializer)
        {
            if (type == null || serializer == null || deserializer == null)
                return;
            CustomSerializer.Add(type, serializer);
            _customDeserializer.Add(type, deserializer);
            Instance.ResetPropertyCache();
        }

        internal bool IsTypeRegistered(Type t) => CustomSerializer.Count != 0 && CustomSerializer.TryGetValue(t, out Serialize _);

        public Type GetGenericTypeDefinition(Type t)
        {
            if (_genericTypeDef.TryGetValue(t, out Type genericTypeDefinition1))
                return genericTypeDefinition1;
            Type genericTypeDefinition2 = t.IsGenericType ? t.GetGenericTypeDefinition() : t;
            _genericTypeDef.Add(t, genericTypeDefinition2);
            return genericTypeDefinition2;
        }

        public Type[] GetGenericArguments(Type t)
        {
            if (_genericTypes.TryGetValue(t, out Type[] genericArguments1))
                return genericArguments1;
            Type[] genericArguments2 = t.GetGenericArguments();
            _genericTypes.Add(t, genericArguments2);
            return genericArguments2;
        }

        public static string CleanUpName(string name)
        {
            return new string(name.Select(new Func<char, char>(char.ToLower)).Where(x => !RemovedCharacters.Contains(x)).ToArray());
        }

        public Dictionary<string, JsonMetadata> Getproperties(
          Type type,
          string typename,
          JsonOption _params)
        {
            if (_propertycache.TryGetValue(typename, out Dictionary<string, JsonMetadata> dictionary1))
                return dictionary1;
            Dictionary<string, JsonMetadata> dictionary2 = new Dictionary<string, JsonMetadata>();
            if (_params.IsIncludeProperty)
            {
                foreach (PropertyInfo property in type.GetProperties(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public))
                {
                    if ((uint)property.GetIndexParameters().Length <= 0U)
                    {
                        JsonMetadata metadata = CreateMetadata(property.PropertyType, property.Name);
                        metadata.Setter = CreateSetMethod(type, property, _params.ShowReadOnlyProperties);
                        if (metadata.Setter != null)
                            metadata.CanWrite = true;
                        metadata.Getter = CreateGetMethod(type, property);
                        string key = CleanUpName(property.Name);
                        dictionary2.Add(key, metadata);
                    }
                }
            }
            if (_params.IsIncludeField)
            {
                foreach (FieldInfo field in type.GetFields(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public))
                {
                    JsonMetadata metadata = CreateMetadata(field.FieldType, field.Name);
                    if (!field.IsLiteral)
                    {
                        metadata.Setter = CreateSetField(type, field);
                        if (metadata.Setter != null)
                            metadata.CanWrite = true;
                        metadata.Getter = CreateGetField(type, field);
                        string key = CleanUpName(field.Name);
                        dictionary2.Add(key, metadata);
                    }
                }
            }
            _propertycache.Add(typename, dictionary2);
            return dictionary2;
        }

        private JsonMetadata CreateMetadata(Type t, string name)
        {
            JsonMetadata metadata = new JsonMetadata();
            JsonInfoType dType = JsonInfoType.Unknown;
            if (t == typeof(int) || t == typeof(int?))
                dType = JsonInfoType.Int;
            else if (t == typeof(long) || t == typeof(long?))
                dType = JsonInfoType.Long;
            else if (t == typeof(float) || t == typeof(float?))
                dType = JsonInfoType.Float;
            else if (t == typeof(char) || t == typeof(char?))
                dType = JsonInfoType.Char;
            else if (t == typeof(byte) || t == typeof(byte?))
                dType = JsonInfoType.Byte;
            else if (t == typeof(Decimal) || t == typeof(Decimal?))
                dType = JsonInfoType.Decimal;
            else if (t == typeof(double) || t == typeof(double?))
                dType = JsonInfoType.Double;
            else if (t == typeof(short) || t == typeof(short?))
                dType = JsonInfoType.Short;
            else if (t.IsGenericType && t.GetGenericTypeDefinition() == typeof(List<>))
                dType = JsonInfoType.List;
            else if (t == typeof(string))
                dType = JsonInfoType.String;
            else if (t == typeof(bool) || t == typeof(bool?))
                dType = JsonInfoType.Bool;
            else if (t == typeof(DateTime) || t == typeof(DateTime?))
                dType = JsonInfoType.DateTime;
            else if (t.IsEnum)
                dType = JsonInfoType.Enum;
            else if (t == typeof(Guid) || t == typeof(Guid?))
                dType = JsonInfoType.Guid;
            else if (t == typeof(StringDictionary))
                dType = JsonInfoType.StringDictionary;
            else if (t == typeof(NameValueCollection))
                dType = JsonInfoType.NameValue;
            else if (t.IsArray)
            {
                metadata.Bt = t.GetElementType();
                dType = t == typeof(byte[]) ? JsonInfoType.ByteArray : JsonInfoType.Array;
            }
            else if (t.Name.Contains("Dictionary"))
            {
                metadata.GenericTypes = Instance.GetGenericArguments(t);
                dType = metadata.GenericTypes.Length == 0 || !(metadata.GenericTypes[0] == typeof(string)) ? JsonInfoType.Dictionary : JsonInfoType.StringKeyDictionary;
            }
            else if (t == typeof(Hashtable))
                dType = JsonInfoType.Hashtable;
            else if (t == typeof(SafeBool) || t == typeof(SafeBool?))
                dType = JsonInfoType.SafeBool;
            else if (t == typeof(SafeByte) || t == typeof(SafeByte?))
                dType = JsonInfoType.SafeByte;
            else if (t == typeof(SafeDecimal) || t == typeof(SafeDecimal?))
                dType = JsonInfoType.SafeDecimal;
            else if (t == typeof(SafeDouble) || t == typeof(SafeDouble?))
                dType = JsonInfoType.SafeDouble;
            else if (t == typeof(SafeFloat) || t == typeof(SafeFloat?))
                dType = JsonInfoType.SafeFloat;
            else if (t == typeof(SafeInt) || t == typeof(SafeInt?))
                dType = JsonInfoType.SafeInt;
            else if (t == typeof(SafeLong) || t == typeof(SafeLong?))
                dType = JsonInfoType.SafeLong;
            else if (t == typeof(SafeSByte) || t == typeof(SafeSByte?))
                dType = JsonInfoType.SafeSByte;
            else if (t == typeof(SafeShort) || t == typeof(SafeShort?))
                dType = JsonInfoType.SafeShort;
            else if (t == typeof(SafeString))
                dType = JsonInfoType.SafeString;
            else if (t == typeof(SafeUInt) || t == typeof(SafeUInt?))
                dType = JsonInfoType.SafeUInt;
            else if (t == typeof(SafeULong) || t == typeof(SafeULong?))
                dType = JsonInfoType.SafeUInt;
            else if (t == typeof(SafeUShort) || t == typeof(SafeUShort?))
                dType = JsonInfoType.SafeUShort;
            else if (t == typeof(BindingData<>))
                dType = JsonInfoType.Dictionary;
            // else if (t == typeof(NotifyValue<>))
            //     dType = JsonInfoType.Dictionary;
            // else if (t == typeof(INotifyValue<>))
            //     dType = JsonInfoType.Dictionary;
            else if ((TheArchitectInjection.Json == null || !TheArchitectInjection.Json.TryGetPropType(t, out dType)) && IsTypeRegistered(t))
                dType = JsonInfoType.Custom;
            if (t.IsValueType && !t.IsPrimitive && !t.IsEnum && t != typeof(Decimal))
                metadata.IsStruct = true;
            metadata.IsInterface = t.IsInterface;
            metadata.IsClass = t.IsClass;
            metadata.IsValueType = t.IsValueType;
            if (t.IsGenericType)
            {
                metadata.IsGenericType = true;
                metadata.Bt = t.GetGenericArguments()[0];
            }
            metadata.Pt = t;
            metadata.Name = name;
            metadata.ChangeType = GetChangeType(t);
            metadata.Type = dType;
            return metadata;
        }

        private static bool TryGetOpCode(short code, out OpCode opCode)
        {
            if (_opCodes != null)
                return _opCodes.TryGetValue(code, out opCode);
            SafeDictionary<short, OpCode> safeDictionary = new SafeDictionary<short, OpCode>();
            foreach (FieldInfo field in typeof(OpCodes).GetFields(BindingFlags.Static | BindingFlags.Public))
            {
                if (typeof(OpCode).IsAssignableFrom(field.FieldType))
                {
                    OpCode opCode1 = (OpCode)field.GetValue((object)null);
                    if (opCode1.OpCodeType != OpCodeType.Nternal)
                        safeDictionary.Add(opCode1.Value, opCode1);
                }
            }
            _opCodes = safeDictionary;
            return _opCodes.TryGetValue(code, out opCode);
        }

        private static Type GetChangeType(Type conversionType) => conversionType.IsGenericType && conversionType.GetGenericTypeDefinition() == typeof(Nullable<>) ? Instance.GetGenericArguments(conversionType)[0] : conversionType;

        internal string GetTypeAssemblyName(Type t)
        {
            if (_tyname.TryGetValue(t, out string typeAssemblyName))
                return typeAssemblyName;
            string assemblyQualifiedName = t.AssemblyQualifiedName;
            _tyname.Add(t, assemblyQualifiedName);
            return assemblyQualifiedName;
        }

        internal Type GetTypeFromCache(string typename)
        {
            if (_typecache.TryGetValue(typename, out Type typeFromCache))
                return typeFromCache;
            Type type = Type.GetType(typename);
            _typecache.Add(typename, type);
            return type;
        }

        internal static FieldInfo GetGetterBackingField(PropertyInfo autoProperty)
        {
            MethodInfo getMethod = autoProperty.GetGetMethod();
            if (!getMethod.IsDefined(typeof(CompilerGeneratedAttribute), false))
                return null;
            byte[] numArray1 = getMethod.GetMethodBody()?.GetILAsByteArray() ?? new byte[0];
            int startIndex;
            OpCode opCode;
            for (int index1 = 0; index1 < numArray1.Length; index1 = startIndex + (opCode.OperandType == OperandType.InlineNone ? 0 : (opCode.OperandType == OperandType.ShortInlineBrTarget || opCode.OperandType == OperandType.ShortInlineI || opCode.OperandType == OperandType.ShortInlineVar ? 1 : (opCode.OperandType == OperandType.InlineVar ? 2 : (opCode.OperandType == OperandType.InlineI8 || opCode.OperandType == OperandType.InlineR ? 8 : (opCode.OperandType == OperandType.InlineSwitch ? 4 * (BitConverter.ToInt32(numArray1, startIndex) + 1) : 4))))))
            {
                byte[] numArray2 = numArray1;
                int index2 = index1;
                startIndex = index2 + 1;
                byte code = numArray2[index2];
                if (!TryGetOpCode(code, out opCode) && (startIndex >= numArray1.Length || !TryGetOpCode((short)(code * 256 + numArray1[startIndex++]), out opCode)))
                    throw new NotSupportedException("Unknown IL code detected.");
                if (opCode == OpCodes.Ldfld && opCode.OperandType == OperandType.InlineField && startIndex + 4 <= numArray1.Length)
                    return getMethod.Module.ResolveMember(BitConverter.ToInt32(numArray1, startIndex), getMethod.DeclaringType?.GetGenericArguments(), null) as FieldInfo;
            }
            return null;
        }

        internal object FastCreateList(Type objtype, int capacity)
        {
            if (!Utilities.IsRuntimeDotNetCore)
                return Activator.CreateInstance(objtype);
            try
            {
                int capacity1 = 10;
                if (capacity > 10)
                    capacity1 = capacity;
                CreateList createList1 = (CreateList)null;
                if (_conlistcache.TryGetValue(objtype, out createList1))
                    return createList1 != null ? createList1(capacity1) : FastCreateInstance(objtype);
                if (objtype.GetConstructor(new Type[1]
                {
                    typeof (int)
                }) != null)
                {
                    DynamicMethod dynamicMethod = new DynamicMethod("_fcil", objtype, new Type[1]
                    {
                        typeof (int)
                    }, true);
                    ILGenerator ilGenerator = dynamicMethod.GetILGenerator();
                    ilGenerator.Emit(OpCodes.Ldarg_0);
                    ilGenerator.Emit(OpCodes.Newobj, objtype.GetConstructor(new Type[1]
                    {
                        typeof (int)
                    }));
                    ilGenerator.Emit(OpCodes.Ret);
                    CreateList createList2 = (CreateList)dynamicMethod.CreateDelegate(typeof(CreateList));
                    _conlistcache.Add(objtype, createList2);
                    return createList2(capacity1);
                }
                _conlistcache.Add(objtype, (CreateList)null);
                return FastCreateInstance(objtype);
            }
            catch (Exception ex)
            {
                throw new Exception(string.Format("Failed to fast create instance for type '{0}' from assembly '{1}'", objtype.FullName, objtype.AssemblyQualifiedName), ex);
            }
        }

        internal object FastCreateInstance(Type objtype)
        {
            if (!Utilities.IsRuntimeDotNetCore)
                return Activator.CreateInstance(objtype);
            try
            {
                CreateObject createObject = (CreateObject)null;
                if (_constrcache.TryGetValue(objtype, out createObject))
                    return createObject();
                if (objtype.IsClass)
                {
                    DynamicMethod dynamicMethod = new DynamicMethod("_fcic", objtype, (Type[])null, true);
                    ILGenerator ilGenerator = dynamicMethod.GetILGenerator();
                    ilGenerator.Emit(OpCodes.Newobj, objtype.GetConstructor(Type.EmptyTypes));
                    ilGenerator.Emit(OpCodes.Ret);
                    createObject = (CreateObject)dynamicMethod.CreateDelegate(typeof(CreateObject));
                    _constrcache.Add(objtype, createObject);
                }
                else
                {
                    DynamicMethod dynamicMethod = new DynamicMethod("_fcis", typeof(object), (Type[])null, true);
                    ILGenerator ilGenerator = dynamicMethod.GetILGenerator();
                    LocalBuilder local = ilGenerator.DeclareLocal(objtype);
                    ilGenerator.Emit(OpCodes.Ldloca_S, local);
                    ilGenerator.Emit(OpCodes.Initobj, objtype);
                    ilGenerator.Emit(OpCodes.Ldloc_0);
                    ilGenerator.Emit(OpCodes.Box, objtype);
                    ilGenerator.Emit(OpCodes.Ret);
                    createObject = (CreateObject)dynamicMethod.CreateDelegate(typeof(CreateObject));
                    _constrcache.Add(objtype, createObject);
                }
                return createObject();
            }
            catch (Exception ex)
            {
                throw new Exception(string.Format("Failed to fast create instance for type '{0}' from assembly '{1}'\n'{2}'", objtype.FullName, objtype.AssemblyQualifiedName, ex));
            }
        }

        private static GenericSetter CreateSetField(Type type, FieldInfo fieldInfo) => !Utilities.IsRuntimeDotNetCore ? new GenericSetter(fieldInfo.SetValue) : BuildSetAccessor(type, fieldInfo);

        private static GenericSetter CreateSetMethod(
          Type type,
          PropertyInfo propertyInfo,
          bool ShowReadOnlyProperties)
        {
            return !Utilities.IsRuntimeDotNetCore ? new GenericSetter(propertyInfo.SetValue) : BuildSetAccessor(propertyInfo.GetSetMethod(ShowReadOnlyProperties));
        }

        private static GenericSetter BuildSetAccessor(MethodInfo method)
        {
            ParameterExpression parameterExpression1 = null;
            ParameterExpression parameterExpression2 = null;
            return Expression.Lambda<GenericSetter>(Expression.Call(Expression.Convert(parameterExpression1, method.DeclaringType), method, Expression.Convert(parameterExpression2, method.GetParameters()[0].ParameterType)), parameterExpression1, parameterExpression2).Compile();
        }

        private static GenericGetter BuildGetAccessor(MethodInfo method)
        {
            if (method.DeclaringType == null)
                return null;
            return ((Expression<GenericGetter>)(obj => Expression.Call(Expression.Convert((Expression)obj, method.DeclaringType), method))).Compile();
        }

        private static GenericSetter BuildSetAccessor(Type type, FieldInfo fieldInfo)
        {
            ParameterExpression parameterExpression = null;
            return ((Expression<GenericSetter>)((obj1, obj2) => Expression.Assign(Expression.Field(Expression.Convert(parameterExpression, type), fieldInfo), Expression.Convert((Expression)obj2, fieldInfo.FieldType)))).Compile();
        }

        private static GenericGetter BuildGetAccessor(Type type, FieldInfo fieldInfo)
        {
            ParameterExpression parameterExpression = null;
            return Expression.Lambda<GenericGetter>(Expression.Convert(Expression.Field(Expression.Convert(parameterExpression, type), fieldInfo), typeof(object)), parameterExpression).Compile();
        }

        private static GenericGetter CreateGetField(Type type, FieldInfo fieldInfo)
        {
            if (!Utilities.IsRuntimeDotNetCore)
                return new GenericGetter(fieldInfo.GetValue);
            DynamicMethod dynamicMethod = new DynamicMethod("_cgf", typeof(object), new Type[1]
            {
                typeof(object)
            }, type, true);
            ILGenerator ilGenerator = dynamicMethod.GetILGenerator();
            if (!type.IsClass)
            {
                LocalBuilder local = ilGenerator.DeclareLocal(type);
                ilGenerator.Emit(OpCodes.Ldarg_0);
                ilGenerator.Emit(OpCodes.Unbox_Any, type);
                ilGenerator.Emit(OpCodes.Stloc_0);
                ilGenerator.Emit(OpCodes.Ldloca_S, local);
                ilGenerator.Emit(OpCodes.Ldfld, fieldInfo);
                if (fieldInfo.FieldType.IsValueType)
                    ilGenerator.Emit(OpCodes.Box, fieldInfo.FieldType);
            }
            else
            {
                ilGenerator.Emit(OpCodes.Ldarg_0);
                ilGenerator.Emit(OpCodes.Ldfld, fieldInfo);
                if (fieldInfo.FieldType.IsValueType)
                    ilGenerator.Emit(OpCodes.Box, fieldInfo.FieldType);
            }
            ilGenerator.Emit(OpCodes.Ret);
            return (GenericGetter)dynamicMethod.CreateDelegate(typeof(GenericGetter));
        }

        private static GenericGetter CreateGetMethod(Type type, PropertyInfo propertyInfo)
        {
            if (!Utilities.IsRuntimeDotNetCore)
                return new GenericGetter(propertyInfo.GetValue);
            MethodInfo getMethod = propertyInfo.GetGetMethod();
            if (getMethod == (MethodInfo)null)
                return (GenericGetter)null;
            DynamicMethod dynamicMethod = new DynamicMethod("_cgm", typeof(object), new Type[1]
            {
                typeof(object)
            }, type, true);
            ILGenerator ilGenerator = dynamicMethod.GetILGenerator();
            if (!type.IsClass)
            {
                LocalBuilder local = ilGenerator.DeclareLocal(type);
                ilGenerator.Emit(OpCodes.Ldarg_0);
                ilGenerator.Emit(OpCodes.Unbox_Any, type);
                ilGenerator.Emit(OpCodes.Stloc_0);
                ilGenerator.Emit(OpCodes.Ldloca_S, local);
                ilGenerator.EmitCall(OpCodes.Call, getMethod, (Type[])null);
                if (propertyInfo.PropertyType.IsValueType)
                    ilGenerator.Emit(OpCodes.Box, propertyInfo.PropertyType);
            }
            else
            {
                if (!getMethod.IsStatic)
                {
                    ilGenerator.Emit(OpCodes.Ldarg_0);
                    ilGenerator.Emit(OpCodes.Castclass, propertyInfo.DeclaringType);
                    ilGenerator.EmitCall(OpCodes.Callvirt, getMethod, (Type[])null);
                }
                else
                    ilGenerator.Emit(OpCodes.Call, getMethod);
                if (propertyInfo.PropertyType.IsValueType)
                    ilGenerator.Emit(OpCodes.Box, propertyInfo.PropertyType);
            }
            ilGenerator.Emit(OpCodes.Ret);
            return (GenericGetter)dynamicMethod.CreateDelegate(typeof(GenericGetter));
        }

        internal Getters[] GetGetters(Type type, JsonOption _param)
        {
            List<Type> ignoreAttributes = _param.IgnoreAttributes;
            if (_getterscache.TryGetValue(type, out Getters[] getters1))
                return getters1;
            List<Getters> gettersList1 = new List<Getters>();
            Getters getters2;
            if (_param.IsIncludeProperty)
            {
                foreach (PropertyInfo property in type.GetProperties())
                {
                    if ((uint)property.GetIndexParameters().Length <= 0U && property.CanWrite)
                    {
                        if (ignoreAttributes != null && ignoreAttributes.Count > 0)
                        {
                            bool flag = false;
                            foreach (Type attributeType in ignoreAttributes)
                            {
                                if (property.IsDefined(attributeType, false))
                                {
                                    flag = true;
                                    break;
                                }
                            }
                            if (flag)
                                continue;
                        }
                        GenericGetter getMethod = CreateGetMethod(type, property);
                        if (getMethod != null)
                        {
                            List<Getters> gettersList2 = gettersList1;
                            getters2 = new Getters
                            {
                                Getter = getMethod,
                                Name = property.Name
                            };
                            Getters getters3 = getters2;
                            gettersList2.Add(getters3);
                        }
                    }
                }
            }
            if (_param.IsIncludeField)
            {
                foreach (FieldInfo field in type.GetFields())
                {
                    if (ignoreAttributes != null && ignoreAttributes.Count > 0)
                    {
                        bool flag = false;
                        foreach (Type attributeType in ignoreAttributes)
                        {
                            if (field.IsDefined(attributeType, false))
                            {
                                flag = true;
                                break;
                            }
                        }
                        if (flag)
                            continue;
                    }
                    if (!field.IsLiteral)
                    {
                        GenericGetter getField = CreateGetField(type, field);
                        if (getField != null)
                        {
                            List<Getters> gettersList3 = gettersList1;
                            getters2 = new Getters
                            {
                                Getter = getField,
                                Name = field.Name
                            };
                            Getters getters4 = getters2;
                            gettersList3.Add(getters4);
                        }
                    }
                }
            }
            Getters[] array = gettersList1.ToArray();
            _getterscache.Add(type, array);
            return array;
        }

        internal void ResetPropertyCache() => _propertycache = new SafeDictionary<string, Dictionary<string, JsonMetadata>>();

        internal void ClearReflectionCache()
        {
            _tyname = new SafeDictionary<Type, string>(10);
            _typecache = new SafeDictionary<string, Type>(10);
            _constrcache = new SafeDictionary<Type, CreateObject>(10);
            _conlistcache = new SafeDictionary<Type, CreateList>(10);
            _getterscache = new SafeDictionary<Type, Getters[]>(10);
            _propertycache = new SafeDictionary<string, Dictionary<string, JsonMetadata>>(10);
            _genericTypes = new SafeDictionary<Type, Type[]>(10);
            _genericTypeDef = new SafeDictionary<Type, Type>(10);
        }

        private delegate object CreateObject();
    }
}
