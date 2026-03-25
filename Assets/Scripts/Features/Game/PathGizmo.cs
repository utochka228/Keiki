using System.Collections.Generic;
using UnityEngine;

namespace Keiki.Features.Game
{
    public class PathGizmo : MonoBehaviour
    {
        [System.Serializable]
        public class Path
        {
            public List<Vector2> Points = new List<Vector2>();
            public Color Color = Color.green;
        }

        public List<Path> Paths = new List<Path>();
        public float HandleSize = 0.1f;
        public bool ShowLabels = true;

        private void OnDrawGizmos()
        {
            if (Paths == null) return;

            foreach (var path in Paths)
            {
                if (path.Points == null || path.Points.Count == 0) continue;

                Gizmos.color = path.Color;
                Vector3 prevPoint = transform.TransformPoint(path.Points[0]);

                for (int i = 0; i < path.Points.Count; i++)
                {
                    Vector3 worldPoint = transform.TransformPoint(path.Points[i]);
                    Gizmos.DrawSphere(worldPoint, HandleSize * 0.5f);
                    
                    if (i > 0)
                    {
                        Gizmos.DrawLine(prevPoint, worldPoint);
                    }
                    prevPoint = worldPoint;

                    #if UNITY_EDITOR
                    if (ShowLabels)
                    {
                        UnityEditor.Handles.Label(worldPoint + Vector3.up * HandleSize, i.ToString());
                    }
                    #endif
                }
            }
        }
    }
}
