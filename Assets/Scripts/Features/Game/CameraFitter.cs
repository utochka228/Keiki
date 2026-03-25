using UnityEngine;

namespace Keiki.Features.Game
{
    [RequireComponent(typeof(Camera))]
    public class CameraFitter : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer _targetSprite;
        [SerializeField] private float _padding = 1f;
        [SerializeField] private Camera _camera;

        private void Awake()
        {
            _camera = GetComponent<Camera>();
        }

        [ContextMenu("Fit")]
        public void Fit()
        {
            if (_camera == null || _targetSprite == null || _targetSprite.sprite == null)
            {
                return;
            }

            Bounds bounds = _targetSprite.bounds;
            
            float screenAspect = _camera.aspect;
            float targetAspect = bounds.size.x / bounds.size.y;

            float halfHeight = bounds.size.y / 2f;
            float halfWidth = bounds.size.x / 2f;

            if (screenAspect >= targetAspect)
            {
                _camera.orthographicSize = halfHeight + _padding;
            }
            else
            {
                _camera.orthographicSize = (halfWidth / screenAspect) + _padding;
            }
            
            Vector3 center = bounds.center;
            center.z = transform.position.z;
            transform.position = center;
        }
    }
}
