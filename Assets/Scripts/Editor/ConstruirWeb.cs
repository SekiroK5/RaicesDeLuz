using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Menú Raíces de Luz > Construir WebGL (itch.io). Genera el juego para navegador en Builds/WebGL con los ajustes que
/// funcionan en itch.io: Gzip con descompresión en el navegador y sin caché de datos (con caché, itch.io deja la
/// carga detenida en 90 %).
/// En consola (Unity cerrado): Unity -batchmode -quit -projectPath . -executeMethod ConstruirWeb.Construir
/// </summary>
public static class ConstruirWeb
{
    public const string Carpeta = "Builds/WebGL";

    [MenuItem("Raices de Luz/Construir WebGL (itch.io)")]
    public static void Construir()
    {
        // El build usa WebGL, pero al terminar se regresa a la plataforma con la que se edita (Windows o Android):
        // con WebGL activa, el editor de Unity 6.6 dibuja algunos paneles en rosa
        var anterior = EditorUserBuildSettings.activeBuildTarget;
        var grupoAnterior = BuildPipeline.GetBuildTargetGroup(anterior);
        if (anterior == BuildTarget.WebGL) { anterior = BuildTarget.StandaloneWindows64; grupoAnterior = BuildTargetGroup.Standalone; }
        try { ConstruirInterno(); }
        finally { EditorUserBuildSettings.SwitchActiveBuildTarget(grupoAnterior, anterior); }
    }

    static void ConstruirInterno()
    {

        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback = true;
        PlayerSettings.WebGL.dataCaching = false;
        PlayerSettings.WebGL.template = "APPLICATION:Default";
        PlayerSettings.defaultWebScreenWidth = 1280;
        PlayerSettings.defaultWebScreenHeight = 720;
        PlayerSettings.runInBackground = true;
        // Menos código generado: el build ocupa menos y la compilación usa menos memoria
        PlayerSettings.SetIl2CppCodeGeneration(UnityEditor.Build.NamedBuildTarget.WebGL, UnityEditor.Build.Il2CppCodeGeneration.OptimizeSize);
        PlayerSettings.stripEngineCode = true;

        string[] escenas = EditorBuildSettings.scenes.Where(e => e.enabled).Select(e => e.path).ToArray();
        if (Directory.Exists(Carpeta)) Directory.Delete(Carpeta, true);
        var r = BuildPipeline.BuildPlayer(escenas, Carpeta, BuildTarget.WebGL, BuildOptions.None).summary;
        Debug.Log($"WebGL: {r.result}, {r.totalSize / (1024 * 1024)} MB, {r.totalErrors} errores, escenas: {string.Join(", ", escenas)}");
        if (Application.isBatchMode && r.result != UnityEditor.Build.Reporting.BuildResult.Succeeded) EditorApplication.Exit(1);
    }
}
