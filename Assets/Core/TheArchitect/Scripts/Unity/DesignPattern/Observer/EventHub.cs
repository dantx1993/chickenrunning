using System;
using System.Collections.Generic;

namespace TheArchitect.Unity
{
    /// <summary>
    /// Observer Pattern
    /// </summary>
    public class EventHub : BaseSingleton<EventHub>
    {
        private Dictionary<string, List<Action<object>>> _eventMap = new Dictionary<string, List<Action<object>>>();
        /// <summary>
        /// Register a function to Listen a 1 event
        /// </summary>
        /// <param name="eventName">Event Name - Key</param>
        /// <param name="callback">Action to call when update event</param>
        public void RegisterEvent(string eventName, Action<object> callback)
        {
            if (!_eventMap.ContainsKey(eventName))
            {
                _eventMap.Add(eventName, new List<Action<object>>());
            }
            List<Action<object>> listAction = _eventMap[eventName];
            listAction.Add(callback);
        }

        /// <summary>
        /// Call it when you need Remove your listener 
        /// </summary>
        /// <param name="eventName">Event Name - Key</param>
        /// <param name="callback">Action to remove</param>
        public void RemoveEvent(string eventName, Action<object> callback)
        {
            if (_eventMap.ContainsKey(eventName) && _eventMap[eventName].Contains(callback))
            {
                List<Action<object>> listAction = _eventMap[eventName];
                listAction.Remove(callback);
            }
        }

        /// <summary>
        /// Call it when you need a listener listen your event
        /// </summary>
        /// <param name="eventName">Event Name - Key</param>
        /// <param name="data">Data to Update</param>
        public void UpdateEvent(string eventName, object data)
        {
            if (_eventMap.ContainsKey(eventName))
            {
                List<Action<object>> listAction = _eventMap[eventName];
                for (int index = _eventMap[eventName].Count - 1; index >= 0; --index)
                {
                    try
                    {
                        if(_eventMap[eventName][index].Target != null)
                        {
                            _eventMap[eventName][index].Invoke(data);
                        }
                        else
                        {
                            _eventMap[eventName].RemoveAt(index);
                        }
                    }
                    catch
                    {
                        if(index >= 0 && index < _eventMap[eventName].Count)
                        {
                            _eventMap[eventName].RemoveAt(index);
                        }
                    }
                }
            }
        }
    }
}