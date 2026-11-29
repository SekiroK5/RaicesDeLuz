using UnityEditor;
using UnityEngine;

/// <summary>
/// Ajustes de importación de todo el arte de Assets/Art: sprites sin compresión (el pixel art se ve nítido), escala
/// (pixeles por unidad) por carpeta, pivote en los pies para personajes y objetos, y bordes 9-slice en la interfaz.
/// </summary>
public class ImportadorArte : AssetPostprocessor
{
    void OnPreprocessTexture()
    {
        if (!assetPath.StartsWith("Assets/Art/")) return;
        var ti = (TextureImporter)assetImporter;
        ti.textureType = TextureImporterType.Sprite;
        ti.spriteImportMode = SpriteImportMode.Single;
        ti.alphaIsTransparency = true;
        ti.mipmapEnabled = false;
        ti.filterMode = FilterMode.Bilinear;
        ti.wrapMode = TextureWrapMode.Clamp;
        ti.textureCompression = assetPath.Contains("/Fondos/") ? TextureImporterCompression.CompressedHQ : TextureImporterCompression.Uncompressed;
        ti.maxTextureSize = 2048;

        var s = new TextureImporterSettings();
        ti.ReadTextureSettings(s);
        s.spriteMeshType = SpriteMeshType.FullRect;
        s.spritePixelsPerUnit = assetPath.Contains("/Lumi/") ? 140 : 100;
        bool alPiso = assetPath.Contains("/Lumi/") || assetPath.Contains("/Objetos/") || assetPath.Contains("/Ceiba/ceiba_arbol") || assetPath.Contains("/Ceiba/ceiba_dormido");
        s.spriteAlignment = (int)(alPiso ? SpriteAlignment.BottomCenter : SpriteAlignment.Center);
        ti.SetTextureSettings(s);

        if (assetPath.Contains("/UI/boton") || assetPath.Contains("/UI/panel") || assetPath.Contains("/UI/dialogo"))
            ti.spriteBorder = new Vector4(20, 20, 20, 20);
    }
}
