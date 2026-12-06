using System.Runtime.InteropServices;
using UnityEngine;

/// <summary>
/// Sends short text messages to screen readers in WebGL builds, using a hidden ARIA live region
/// on the web page (see ScreenReaderBridge.jslib). In the Unity Editor and other platforms,
/// the message is written to the Console so it can be tested.
/// </summary>
public static class ScreenReaderAnnouncer
{
#if UNITY_WEBGL && !UNITY_EDITOR
    // Implemented in Assets/Plugins/WebGL/ScreenReaderBridge.jslib.
    [DllImport("__Internal")]
    private static extern void AnnounceToScreenReader(string message);
#endif

    /// <summary>Announces a message to assistive technology.</summary>
    /// <param name="message">Plain text to be read aloud by the screen reader.</param>
    public static void Announce(string message)
    {
        if (string.IsNullOrEmpty(message))
        {
            return;
        }

#if UNITY_WEBGL && !UNITY_EDITOR
        AnnounceToScreenReader(message);
#else
        Debug.Log("[ScreenReader] " + message);
#endif
    }
}
