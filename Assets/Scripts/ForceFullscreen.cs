using UnityEngine;

// Start-Einstellungen für den Build:
// - Immer Vollbild (randloses Fenster in nativer Auflösung). Unity merkt sich sonst den letzten
//   Fenstermodus in der Registry und überschreibt damit die Projekteinstellung. Alt+Enter wechselt
//   während des Spiels weiterhin.
// - Die rote Fehlerkonsole von Development-Builds ausblenden (z. B. "NuiInitialize Failed", wenn
//   keine Kinect angeschlossen ist). Die Fehler stehen weiterhin in Player.log.
public static class ForceFullscreen
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Apply()
    {
#if !UNITY_EDITOR
        Debug.developerConsoleEnabled = false;

        int w = Display.main.systemWidth;
        int h = Display.main.systemHeight;
        Screen.SetResolution(w, h, FullScreenMode.FullScreenWindow);
#endif
    }
}
