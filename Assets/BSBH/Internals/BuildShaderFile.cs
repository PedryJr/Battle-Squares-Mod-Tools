#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using System.IO;

public class ShaderBundleBuilder : MonoBehaviour
{
    [Tooltip("The shader to bundle")]
    public Shader shader;
    [SerializeField] public string name;
    [SerializeField] public string fileName;
    [SerializeField] public string pathToModAssets;

    private void OnDrawGizmos()
    {
        int startOfName = 0;
        if (shader.name.Contains('/')) startOfName = shader.name.LastIndexOf('/') + 1;
        name = shader.name.Substring(startOfName, shader.name.Length - startOfName);
    }
}

[CustomEditor(typeof(ShaderBundleBuilder))]
public class ShaderBundleBuilderEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        GUILayout.Space(10);
        if (GUILayout.Button("Build Shader AssetBundle")) Build((ShaderBundleBuilder)target);
    }

    private void Build(ShaderBundleBuilder builder)
    {
        if (builder.shader == null)
        {
            Debug.LogError("ShaderBundleBuilder: No Shader assigned.");
            return;
        }
        if (string.IsNullOrWhiteSpace(builder.fileName))
        {
            Debug.LogError("ShaderBundleBuilder: File name is empty.");
            return;
        }
        if (string.IsNullOrWhiteSpace(builder.pathToModAssets))
        {
            Debug.LogError("ShaderBundleBuilder: Mod assets path is empty.");
            return;
        }

        string shaderPath = AssetDatabase.GetAssetPath(builder.shader);
        if (string.IsNullOrEmpty(shaderPath))
        {
            Debug.LogError($"ShaderBundleBuilder: Could not find asset path for shader '{builder.shader.name}'.");
            return;
        }

        AssetImporter importer = AssetImporter.GetAtPath(shaderPath);
        if (importer == null)
        {
            Debug.LogError($"ShaderBundleBuilder: Could not get AssetImporter for shader at path '{shaderPath}'.");
            return;
        }

        string bundleFileName = builder.fileName.ToLower() + ".shd";
        importer.assetBundleName = bundleFileName;
        importer.SaveAndReimport();

        string tempBuildPath = Path.Combine("Temp", "ShaderBundleBuild");
        if (Directory.Exists(tempBuildPath))
            Directory.Delete(tempBuildPath, true);
        Directory.CreateDirectory(tempBuildPath);

        BuildPipeline.BuildAssetBundles(
            tempBuildPath,
            BuildAssetBundleOptions.None,
            EditorUserBuildSettings.activeBuildTarget
        );

        string sourceBundlePath = Path.Combine(tempBuildPath, bundleFileName);
        if (!File.Exists(sourceBundlePath))
        {
            Debug.LogError($"ShaderBundleBuilder: Asset bundle was not created at expected path '{sourceBundlePath}'. Build may have failed.");
            importer.assetBundleName = string.Empty;
            importer.SaveAndReimport();
            return;
        }

        Directory.CreateDirectory(builder.pathToModAssets);
        string destinationPath = Path.Combine(builder.pathToModAssets, bundleFileName);
        File.Copy(sourceBundlePath, destinationPath, overwrite: true);

        Directory.Delete(tempBuildPath, true);

        importer.assetBundleName = string.Empty;
        importer.SaveAndReimport();

        AssetDatabase.Refresh();

        Debug.Log($"ShaderBundleBuilder: Successfully built shader bundle '{bundleFileName}' for shader '{builder.name}' at '{destinationPath}'.");
    }
}
#endif