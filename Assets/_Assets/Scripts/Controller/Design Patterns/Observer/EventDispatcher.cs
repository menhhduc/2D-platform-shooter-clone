using UnityEngine;
using System.Collections.Generic;
using System;

public class EventDispatcher : MonoBehaviour
{
    private Dictionary<EventID, List<Action<Component, object>>> listenersDict = new Dictionary<EventID, List<Action<Component, object>>>();

    public static bool IsNull => instance == null;

    private static EventDispatcher instance;

    public static EventDispatcher Instance
    {
        get
        {
            if (instance == null)
            {
                var singletonObj = new GameObject();
                instance = singletonObj.AddComponent<EventDispatcher>();
                singletonObj.name = "Singleton EventDispatcher";
                Debug.LogFormat("Create singleton : {0}", singletonObj.name);
            }
            return instance;
        }
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
        }
    }

    private void OnDestroy()
    {
        if (instance == this) instance = null;
    }
    
    public void RegisterListener(EventID id, Action<Component, object> callback)
    {
        if (listenersDict.ContainsKey(id))
        {
            listenersDict[id].Add(callback);
        }
        else
        {
            var newList = new List<Action<Component, object>>();
            newList.Add(callback);
            listenersDict.Add(id, newList);
        }
    }

    public void PostEvent(EventID id, Component sender, object param = null)
    {
        List<Action<Component, object>> actionList;
        if (listenersDict.TryGetValue(id, out actionList))
        {
            for (int i = 0, amount = actionList.Count; i < amount; i++)
            {
                try
                {
                    actionList[i](sender, param);
                }
                catch (Exception e)
                {
                    actionList.RemoveAt(i);
                    if (actionList.Count == 0)
                    {
                        listenersDict.Remove(id);
                    }

                    amount--;
                    i--;
                }
            }
        }
    }
    
    public void UnregisterListener(EventID id, Action<Component, object> callback)
    {
        List<Action<Component, object>> actionList;
        if (listenersDict.TryGetValue(id, out actionList))
        {
            actionList.Remove(callback);
            if (actionList.Count == 0)
            {
                listenersDict.Remove(id);
            }       
        }
    }

    public void RemoveRedundancies()
    {
        foreach (var keyPairs in listenersDict)
        {
            var listenerList = keyPairs.Value;
            for (int amount = listenerList.Count, i = amount - 1; i >= 0; i--)
            {
                var listener = listenerList[i];
                if (listener == null || listener.Target.Equals(null))
                {
                    listenerList.RemoveAt(i);
                    if (listenerList.Count == 0)
                    {
                        listenersDict.Remove(keyPairs.Key);
                    }

                    i--;
                }
            }
        }
    }
    
    public void ClearAllListeners()
    {
        listenersDict.Clear();
    }

    public int ListenerCount()
    {
        return listenersDict.Count;   
    }
}

#region Extension Methods
public static class EventDispatcherExtension
{
    public static void RegisterListener(this MonoBehaviour sender, EventID id, Action<Component, object> callback)
    {
        EventDispatcher.Instance.RegisterListener(id, callback);
    }

    public static void PostEvent(this MonoBehaviour sender, EventID id, object param)
    {
        EventDispatcher.Instance.PostEvent(id, sender, param);
    }
    
    public static void PostEvent(this MonoBehaviour sender, EventID id)
    {
        EventDispatcher.Instance.PostEvent(id, sender);
    }
}
#endregion
