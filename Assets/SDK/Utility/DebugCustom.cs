#if UNITY_EDITOR
#define DEBUG_ENABLE
#define ASSERT
#endif

using System;
using System.Diagnostics;
using UnityEngine;
using Debug = UnityEngine.Debug;
using Object = UnityEngine.Object;

public class DebugCustom
{
    #region DEBUG LOG

    [Conditional("DEBUG_ENABLE")]
    public static void Log(object content)
    {
        Debug.Log(content);
    }

    [Conditional("DEBUG_ENABLE")]
    public static void LogFormat(string format, params object[] args)
    {
        Debug.Log(string.Format(format, args));
    }

    [Conditional("DEBUG_ENABLE")]
    public static void LogError(object content)
    {
        Debug.LogError(content);
    }

    [Conditional("DEBUG_ENABLE")]
    public static void LogWarning(object content)
    {
        Debug.LogWarning(content);
    }

    [Conditional("DEBUG_ENABLE")]
    public static void LogWarning(object message, Object context)
    {
        Debug.LogWarning(message, context);
    }

    [Conditional("DEBUG_ENABLE")]
    public static void LogWarning(Object context, string format, params object[] args)
    {
        Debug.LogWarning(string.Format(format, args), context);
    }

    [Conditional("DEBUG_ENABLE")]
    public static void Warning(bool condition, object message)
    {
        if (!condition)
        {
            Debug.LogWarning(message);
        }
    }

    [Conditional("DEBUG_ENABLE")]
    public static void Warning(bool condition, object message, Object context)
    {
        if (!condition)
        {
            Debug.LogWarning(message, context);
        }
    }

    [Conditional("DEBUG_ENABLE")]
    public static void Warning(bool condition, Object context, string format, params object[] args)
    {
        if (!condition)
        {
            Debug.LogWarning(string.Format(format, args), context);
        }
    }

    [Conditional("DEBUG_ENABLE")]
    public static void LogException(Exception e)
    {
        Debug.LogException(e);
    }

    #endregion


    #region ASSERT

    /// Thown an exception if condition = false
    [Conditional("ASSERT")]
    public static void Assert(bool condition)
    {
        if (!condition)
        {
            throw new UnityException();
        }
    }

    /// Thown an exception if condition = false, show message on console's log
    [Conditional("ASSERT")]
    public static void Assert(bool condition, string message)
    {
        if (!condition)
        {
            throw new UnityException(message);
        }
    }

    /// Thown an exception if condition = false, show message on console's log
    [Conditional("ASSERT")]
    public static void Assert(bool condition, string format, params object[] args)
    {
        if (!condition)
        {
            throw new UnityException(string.Format(format, args));
        }
    }

    #endregion
}