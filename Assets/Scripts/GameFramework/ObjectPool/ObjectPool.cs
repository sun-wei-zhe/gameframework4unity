// ==================================================
// Copyright (c) CataProject. All rights reserved.
// @Author: SunWeiZhe
// @Maintainer: SunWeiZhe
// @Description: 对象池
// @Date: 2024-7-31
// ==================================================

using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 对象池
/// </summary>
public class ObjectPool<T> where T : new()
{
    private int EXPAND_SIZE = 20;
    private Stack<T> _pool;
    private bool _autoExpandSize;

    public ObjectPool(int defaultCapcity, bool autoExpandSize = true)
    {
        _pool = new Stack<T>(defaultCapcity);
        for (int i = 0; i < defaultCapcity; i++)
        {
            _pool.Push(new T());
        }
        _autoExpandSize = autoExpandSize;
    }

    public T Get()
    {
        if (_pool.Count > 0)
        {
            return _pool.Pop();
        }
        EnsureCapacity();
        if (_pool.Count > 0)
        {
            return _pool.Pop();
        }
        return new T();
    }

    public void Release(T obj)
    {
        _pool.Push(obj);
    }

    private void EnsureCapacity()
    {
        if (!_autoExpandSize)
        {
            return;
        }
        if (_pool.Count > 0)
        {
            return;
        }
        for (int i = 0; i < EXPAND_SIZE; i++)
        {
            _pool.Push(new T());
        }
    }
}

public class Vector2Pool
{
    private static ObjectPool<Vector2> _pool = new ObjectPool<Vector2>(50);

    public static Vector2 Get(float x, float y)
    {
        Vector2 vector2 = _pool.Get();
        vector2.x = x;
        vector2.y = y;
        return vector2;
    }

    public static void Release(Vector2 vector2)
    {
        vector2.x = 0;
        vector2.y = 0;
        _pool.Release(vector2);
    }
}

public class Vector3Pool
{
    private static ObjectPool<Vector3> _pool = new ObjectPool<Vector3>(50);

    public static Vector3 Get(float x, float y, float z)
    {
        Vector3 vector3 = _pool.Get();
        vector3.x = x;
        vector3.y = y;
        vector3.z = z;
        return vector3;
    }

    public static void Release(Vector3 vector3)
    {
        vector3.x = 0;
        vector3.y = 0;
        vector3.z = 0;
        _pool.Release(vector3);
    }
}