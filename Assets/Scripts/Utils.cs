using UnityEngine;


// NOTE: This provides a static container for common generic utilities:
public static class Utils
{
    // NOTE: Enables dev/debug-time assertions that shut down the game during failure.
    // A third parameter can be used for custom callback's like dumping debug logs etc.
    // These will disappear on production builds:
    [System.Diagnostics.Conditional("DEBUG")]
    public static void Assert(
        bool          cond, 
        string        msg    = "[ERROR]: Assert failed.", 
        System.Action onFail = null
    ) 
    {
        if (cond) return;
        Debug.LogError(msg);
        onFail?.Invoke();
        ExitApp();
    }

    // NOTE: Enables exiting the application when running a build version
    // and shutting down the player when run inside the editor:
    public static void ExitApp()
    {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else 
            Application.Quit();
#endif
    }
}