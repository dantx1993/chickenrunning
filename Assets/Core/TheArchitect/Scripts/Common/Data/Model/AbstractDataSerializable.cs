using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;
using UnityEditor;

using TheArchitect.Utils;
using TheArchitect.Common.Injection;

namespace TheArchitect.Model
{
    // TODO: Missing Compress Type: Gzip, 7Zip => add it in future
    public class AbstractDataSerializable<T> : CollectionBase, ISerializable where T : AbstractDataSerializable<T>, new()
    {
        /// <summary>
        /// Version Name 
        /// </summary>
        protected const string VERSION_NAME_KEY = "TheArchitect_Save";

        private static readonly Dictionary<Type, SerializableOption> _mappingOption = new Dictionary<Type, SerializableOption>();

        /// <summary>
        /// Get Instance of AbstractDataSerializable<T>
        /// </summary>
        public static T Instance
        {
            get
            {
                if (!_instances.TryGetValue(typeof(T), out object instance)) // If can't get Value in colection instance
                {
                    instance = Deserialize(); // Try Deserialize
                    _instances.Add(typeof(T), instance); // Add in collection instance
                    ((T)instance).Init((T)instance); // call Init Method;
                }
                return (T)instance;
            }
        }
        /// <summary>
        /// Serializable Option
        /// </summary>
        internal static SerializableOption Option
        {
            get
            {
                if (!_mappingOption.ContainsKey(typeof(T)))
                    _mappingOption[typeof(T)] = new SerializableOption();
                return _mappingOption[typeof(T)];
            }
        }
        private FieldInfo[] SerializationFields() => GetType().GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy);
        private static string FilePath => Path.Combine(TheArchitectInjection.Configuration.CachePath, Option == null || string.IsNullOrWhiteSpace(Option.FileName) ? string.Format("{0}.esd", StringUtils.CreateMD5(typeof(T).Name).ToLower()) : Option.FileName);


        protected AbstractDataSerializable() => AutomaticInitData(SerializationFields());
        protected AbstractDataSerializable(SerializationInfo info, StreamingContext context)
        {
            FieldInfo[] fieldInfos = SerializationFields();
            foreach (FieldInfo fieldInfo in fieldInfos)
            {
                try
                {
                    fieldInfo.SetValue(this, info.GetValue(fieldInfo.Name, fieldInfo.FieldType));
                }
                catch (Exception ex)
                {
                    Debug.LogWarning(string.Format("Deserialize Exception class type:'{0}' field: '{1}'", GetType().Name, fieldInfo.Name));
                    Debug.LogException(ex);
                }
            }
            int oldVersion = 0;
            try
            {
                oldVersion = (int)info.GetValue(VERSION_NAME_KEY, typeof(int));
            }
            catch (Exception ex)
            {
                Debug.LogException(ex);
                Debug.LogWarning($"SerializationInfo '{VERSION_NAME_KEY}' not exits! Set default old version: 0");
            }
            OnLoadVersion(oldVersion, info);
            AutomaticInitData(fieldInfos);
        }

        public static void SetOption(SerializableOption option) => _mappingOption[typeof(T)] = option;

        private void Init(T instance) => Initialize();
        protected virtual void Initialize() { }
        protected virtual void AutomaticInitData(FieldInfo[] fieldInfos)
        {
            foreach (FieldInfo fieldInfo in fieldInfos)
            {
                if (fieldInfo.GetValue(this) == null)
                    fieldInfo.SetValue(this, Activator.CreateInstance(fieldInfo.FieldType));
            }
        }
        protected virtual void OnLoadVersion(int oldVersion, SerializationInfo oldInfo)
        {
        }

        public void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            FieldInfo[] fieldInfoArray = SerializationFields();
            if ((uint)fieldInfoArray.Length > 0U)
            {
                foreach (FieldInfo fieldInfo in fieldInfoArray)
                    info.AddValue(fieldInfo.Name, fieldInfo.GetValue(Instance));
            }
            info.AddValue(VERSION_NAME_KEY, Option.Version);
        }
        /// <summary>
        /// Saved Data to FilePath
        /// </summary>
        public void Serializable()
        {
            Stream serializationStream = (Stream)null;
            try
            {
                using (serializationStream = (Stream)File.Open(FilePath, FileMode.OpenOrCreate))
                {
                    new BinaryFormatter().Serialize(serializationStream, this);
                }
            }
            catch (Exception ex)
            {
                Debug.LogException(ex);
            }
            finally
            {
                serializationStream?.Close();
            }
        }
        /// <summary>
        /// Get Saved Data from FilePath
        /// </summary>
        /// <returns></returns>
        private static T Deserialize()
        {
            // Get File Path:
            string filePath = FilePath;
            if (File.Exists(filePath)) // Check File Exists => Get Data from save file:
            {
                    Stream serializationStream = (Stream)null;
                    try
                    {
                        serializationStream = (Stream)File.Open(filePath, FileMode.Open);
                        return (T)new BinaryFormatter().Deserialize(serializationStream);
                    }
                    catch (Exception ex)
                    {
                        Debug.LogException(ex);
                    }
                    finally
                    {
                        serializationStream?.Close();
                    }
            }
            // If File not exists => return new:
            return new T();
        }
        /// <summary>
        /// Delete Saved File
        /// </summary>
        public void DeleteCache()
        {
            Reset();
            string filePath = FilePath;
            if (!File.Exists(filePath))
                return;
            File.Delete(filePath);
        }
        /// <summary>
        /// Delete All Saved AbstractDataSerializable
        /// </summary>
        public static void DeleteAllSerializable()
        {
            foreach (AbstractDataSerializable<T> dataSerializable in typeof(AbstractDataSerializable<T>).Assembly.GetTypes().Where(t => t.IsSubclassOf(typeof(AbstractDataSerializable<T>)) && !t.IsAbstract).Select(t => (AbstractDataSerializable<T>)Activator.CreateInstance(t)))
                dataSerializable.DeleteCache();
        }
        /// <summary>
        /// Reset All Field to null
        /// </summary>
        protected virtual void Reset()
        {
            foreach (FieldInfo serializationField in SerializationFields())
                serializationField.SetValue(this, null);
        }
    }
}

