
using System;

using UnityEngine;

public static class TransformExtensions
{
    public static void Foreach(this Transform transform, Action<Transform> childAction)
    {
        if (transform.childCount <= 0)
            return;

        for (var i = 0; i < transform.childCount; i++)
        {
            var child = transform.GetChild(i);
            childAction?.Invoke(child);
        }
    }

    public static void DestoryChildren(this Transform transform, int startIndex = 0)
    {
        for (var i = 0; i < transform.childCount; i++)
        {
            if (i < startIndex) continue;
            var child = transform.GetChild(i);
            GameObject.Destroy(child.gameObject);
        }
    }

    public static void SetChildLayer(this Transform transform, int layer)
    {
        foreach (var child in transform.GetComponentsInChildren<Transform>())
        {
            child.gameObject.layer = layer;
        }
    }

    public static void SetChildLayerSameAsParent(this Transform transform)
    {
        SetChildLayer(transform, transform.gameObject.layer);
    }

    public static void SetPosition(this Transform current, float? x = null, float? y = null, float? z = null)
    {
        current.position = new Vector3(x ?? 0, y ?? 0, z ?? 0);
    }

    public static void AddPosition(this Transform current, float? x = null, float? y = null, float? z = null)
    {
        current.position += new Vector3(x ?? 0, y ?? 0, z ?? 0);
    }
}
