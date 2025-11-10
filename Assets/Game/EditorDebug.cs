using UnityEngine;

public static class EditorDebug
{
    [System.Diagnostics.Conditional("UNITY_EDITOR")]
    public static void Log(string msg, Object ctx = null)
    {
        if (ctx)
            Debug.Log($"{msg}", ctx);
        else
            Debug.Log($"{msg}");
    }

    [System.Diagnostics.Conditional("UNITY_EDITOR")]
    public static void LogWarning(string msg, Object ctx = null)
    {
        if (ctx)
            Debug.LogWarning($"{msg}", ctx);
        else
            Debug.LogWarning($"{msg}");
    }

    [System.Diagnostics.Conditional("UNITY_EDITOR")]
    public static void LogError(string msg, Object ctx = null)
    {
        if (ctx)
            Debug.LogError($"{msg}", ctx);
        else
            Debug.LogError($"{msg}");
    }
}