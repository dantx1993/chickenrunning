using System;
using System.Collections.Generic;
using System.Reflection;

using TheArchitect.Extensions;
using TheArchitect.Model;
using TheArchitect.Utils;

namespace TheArchitect
{
    [Serializable]
    public class AbstractData : IDataModel, ICloneable, IDataInitialized
    {
        private Action<IDataModel> _onDataChanged;
        private Action<IDataModel, string> _onAttributeChange;

        public event Action<IDataModel> OnDataChanged
        {
            add => this._onDataChanged += value;
            remove => this._onDataChanged -= value;
        }

        public event Action<IDataModel, string> OnAttributeChange
        {
            add => this._onAttributeChange += value;
            remove => this._onAttributeChange -= value;
        }

        public Dictionary<string, object> ToDictionary()
        {
            Dictionary<string, object> dictionary = new Dictionary<string, object>();
            Dictionary<string, object> fields = this.ToFields();
            foreach (string key in fields.Keys)
                dictionary.Add(key, TheArchitectExtensions.SerializeObject(fields[key]));
            fields.Clear();
            return dictionary;
        }

        protected FieldInfo[] GetFields() => this.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy);

        protected PropertyInfo[] GetProperties() => this.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy);

        public override string ToString() => this.ToJson();

        public virtual string ToJson() => JsonUtils.Serialize(this);

        public void UpdateData(IDataModel data, bool nullAble = true, bool autoDispatch = true)
        {
            this.CopyPropertiesFrom(data, nullAble, propertyName =>
            {
                if (!autoDispatch || this._onAttributeChange == null)
                    return;
                this._onAttributeChange(this, propertyName);
            });
            if (!autoDispatch)
                return;
            this.DispatchDataChanged();
        }

        public void DispatchAttribute(string propertyName, bool autoDispatchDataChanged = true)
        {
            this._onAttributeChange?.Invoke(this, propertyName);
            if (!autoDispatchDataChanged)
                return;
            this.DispatchDataChanged();
        }

        public void DispatchDataChanged()
        {
            _onDataChanged?.Invoke(this);
        }

        public object Clone() => MemberwiseClone();

        public T Clone<T>() where T : AbstractData => (T)Clone();

        protected virtual void AutomaticInitData(FieldInfo[] fieldInfos)
        {
            foreach (FieldInfo fieldInfo in fieldInfos)
            {
                if (fieldInfo.GetValue(this) == null)
                    fieldInfo.SetValue(this, Activator.CreateInstance(fieldInfo.FieldType));
            }
        }

        public virtual void OnDataInitialized(object originAgent)
        {
        }
    }
}
