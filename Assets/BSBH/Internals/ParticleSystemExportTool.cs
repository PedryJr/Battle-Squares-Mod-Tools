#if UNITY_EDITOR
using System.IO;
using UnityEngine;

public class ParticleSystemExportTool : MonoBehaviour
{

    [SerializeField]
    ParticleSystem particleSystem;
    [SerializeField] string name;
    [SerializeField] string pathToModAssets;

    private void OnValidate()
    {
        particleSystem = GetComponent<ParticleSystem>();
    }

    [ContextMenu("Export")]
    void Export()
    {
        ParticleSystemSerializer.SaveToFile(particleSystem, Path.Combine(pathToModAssets, name + ".json"));
    }

    [ContextMenu("Import")]
    void Import()
    {
        ParticleSystemSerializer.LoadFromFile(particleSystem, Path.Combine(pathToModAssets, name + ".json"));
    }

}
#endif