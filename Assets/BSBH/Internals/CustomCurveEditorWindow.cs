#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(AnimationCurveExportTool))]
public class AnimationCurveCreatorTestEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Curve JSON", EditorStyles.boldLabel);

        AnimationCurveExportTool targetScript =
            (AnimationCurveExportTool)target;

        if (GUILayout.Button("Export Curve to JSON"))
        {
            targetScript.ExportJson();
        }

        if (GUILayout.Button("Import Curve from JSON"))
        {
            targetScript.ImportJson();
        }
    }
}
#endif