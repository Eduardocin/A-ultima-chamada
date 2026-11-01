using System.IO;

// Run through Unity Pipeline, outside Assets so this helper is not a gameplay component.
public static class InteractionUiSetup
{
    public static void EnsureTmpResources()
    {
        if (!File.Exists("Assets/TextMesh Pro/Resources/TMP Settings.asset"))
            TMPro.TMP_PackageResourceImporter.ImportResources(true, false, false);
    }
}
