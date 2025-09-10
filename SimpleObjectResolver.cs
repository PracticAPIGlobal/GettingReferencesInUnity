using System;
using System.Collections.Generic;
using UnityEngine;

public class SimpleObjectResolver
{
    private readonly Dictionary<Type, object> _instancePerTypeMap = new();

    public void RegisterInstance<T>(T instance)
    {
        _instancePerTypeMap[typeof(T)] = instance;
    }

    public void Unregister<T>()
    {
        _instancePerTypeMap.Remove(typeof(T));
    }

    public T Resolve<T>()
    {
        Type instanceType = typeof(T);
        if (_instancePerTypeMap.TryGetValue(instanceType, out var instance))
        {
            return (T)instance;
        }

        Debug.LogError($"Couldn't resolve type {instanceType}");
        return default;
    }
}
