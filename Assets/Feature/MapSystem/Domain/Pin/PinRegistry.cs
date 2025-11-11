using System.Collections.Generic;
using UnityEngine;

public class PinRegistry
{
    private readonly Dictionary<string, GameObject> _map = new(64);

    public void Add(string id, GameObject go)
    {
        if (string.IsNullOrEmpty(id) || go == null)
            return;

        if (_map.TryGetValue(id, out GameObject prev) && prev != null)
            Object.Destroy(prev);

        _map[id] = go;
    }

    public void Remove(string id)
    {
        if (string.IsNullOrEmpty(id))
            return;

        if (_map.TryGetValue(id, out GameObject go) && go != null)
            Object.Destroy(go);

        _map.Remove(id);
    }

    public void Clear()
    {
        foreach (KeyValuePair<string, GameObject> key in _map)
            if (key.Value != null)
                Object.Destroy(key.Value);

        _map.Clear();
    }
}
