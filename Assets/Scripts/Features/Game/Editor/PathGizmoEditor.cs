using UnityEditor;
using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using Keiki.Data.Path;

namespace Keiki.Features.Game.Editor
{
    [CustomEditor(typeof(PathGizmo))]
    public class PathGizmoEditor : UnityEditor.Editor
    {
        private PathGizmo _target;
        private float _circleRadius = 1.0f;
        private int _circlePoints = 12;

        private void OnEnable()
        {
            _target = (PathGizmo)target;
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            EditorGUILayout.PropertyField(serializedObject.FindProperty("Paths"), true);
            EditorGUILayout.PropertyField(serializedObject.FindProperty("HandleSize"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("ShowLabels"));

            if (GUILayout.Button("Add Empty Path"))
            {
                _target.Paths.Add(new PathGizmo.Path());
                EditorUtility.SetDirty(_target);
            }

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Circle Path Configuration", EditorStyles.boldLabel);
            _circleRadius = EditorGUILayout.FloatField("Radius", _circleRadius);
            _circlePoints = EditorGUILayout.IntField("Points Count", _circlePoints);
            if (_circlePoints < 3) _circlePoints = 3;

            if (GUILayout.Button("Add Circular Path"))
            {
                AddCircularPath();
            }

            if (GUILayout.Button("Clear All Paths"))
            {
                if (EditorUtility.DisplayDialog("Clear All Paths", "Are you sure you want to clear all paths?", "Yes", "No"))
                {
                    Undo.RecordObject(_target, "Clear All Paths");
                    _target.Paths.Clear();
                    EditorUtility.SetDirty(_target);
                }
            }

            EditorGUILayout.Space();

            if (GUILayout.Button("Copy to Clipboard (Unity JSON)"))
            {
                CopyToClipboard();
            }

            if (GUILayout.Button("Paste from Clipboard (Unity JSON)"))
            {
                PasteFromClipboard();
            }

            serializedObject.ApplyModifiedProperties();
        }

        private void AddCircularPath()
        {
            Undo.RecordObject(_target, "Add Circular Path");
            var path = new PathGizmo.Path { Color = Color.blue };
            for (int i = 0; i < _circlePoints; i++)
            {
                float angle = i * 2.0f * Mathf.PI / _circlePoints;
                path.Points.Add(new Vector2(Mathf.Cos(angle) * _circleRadius, Mathf.Sin(angle) * _circleRadius));
            }
            // Add the first point again to close the circle if it's supposed to be closed, 
            // but the current gizmo draw logic handles lines between points.
            // If the user wants a closed loop, they'd add the first point again.
            // Let's add the first point again to close the path visually as it's a circle.
            path.Points.Add(path.Points[0]);

            _target.Paths.Add(path);
            EditorUtility.SetDirty(_target);
        }

        private void CopyToClipboard()
        {
            var pathDataList = _target.Paths.Select(p => new PathData(p.Points)).ToList();
            string json = JsonUtility.ToJson(new PathDataListWrapper { Paths = pathDataList });
            EditorGUIUtility.systemCopyBuffer = json;
            Debug.Log("Path data copied to clipboard.");
        }

        private void PasteFromClipboard()
        {
            string json = EditorGUIUtility.systemCopyBuffer;
            if (string.IsNullOrEmpty(json)) return;

            try
            {
                var wrapper = JsonUtility.FromJson<PathDataListWrapper>(json);
                if (wrapper != null && wrapper.Paths != null)
                {
                    Undo.RecordObject(_target, "Paste Paths");
                    _target.Paths.Clear();
                    foreach (var pathData in wrapper.Paths)
                    {
                        _target.Paths.Add(new PathGizmo.Path
                        {
                            Points = pathData.Points.ToList(),
                            Color = Color.green
                        });
                    }
                    EditorUtility.SetDirty(_target);
                    Debug.Log("Path data pasted from clipboard.");
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError("Failed to paste path data: " + e.Message);
            }
        }

        [System.Serializable]
        private class PathDataListWrapper
        {
            public List<PathData> Paths;
        }

        private void OnSceneGUI()
        {
            if (_target.Paths == null) return;

            bool changed = false;

            foreach (var path in _target.Paths)
            {
                for (int i = 0; i < path.Points.Count; i++)
                {
                    Vector3 worldPoint = _target.transform.TransformPoint(path.Points[i]);
                    float size = HandleUtility.GetHandleSize(worldPoint) * _target.HandleSize;

                    EditorGUI.BeginChangeCheck();
                    Vector3 newWorldPoint = Handles.FreeMoveHandle(worldPoint, size, Vector3.zero, Handles.SphereHandleCap);
                    if (EditorGUI.EndChangeCheck())
                    {
                        Undo.RecordObject(_target, "Move Path Point");
                        path.Points[i] = _target.transform.InverseTransformPoint(newWorldPoint);
                        changed = true;
                    }
                }
            }

            if (changed)
            {
                EditorUtility.SetDirty(_target);
            }
        }
    }
}
