using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Keiki.Core.Infrastructure.Addressable.Interfaces;
using Keiki.Features.Game.Idle.Configs;
using UnityEngine;
using UnityEngine.U2D;

namespace Keiki.Features.Game.Idle
{
    public class UserIdleTraceLinePresenter : IDisposable
    {
        private readonly IAddressableService _addressableService;
        private readonly UserIdleTraceLineSettings _settings;

        private readonly List<GameObject> _dotObjects = new();
        private readonly List<SpriteRenderer> _dotRenderers = new();

        private GameObject _rootObject;
        private GameObject _startMarkerObject;
        private GameObject _endMarkerObject;
        private SpriteRenderer _startMarkerRenderer;
        private SpriteRenderer _endMarkerRenderer;
        private SpriteAtlas _starAtlas;
        private SpriteAtlas _dotAtlas;
        private Sprite _startSprite;
        private Sprite _endSprite;
        private Sprite _dotSprite;
        private bool _isDisposed;
        private bool _isLoading;
        private bool _isShowing;
        private Vector3[] _currentPathPositions;
        private Vector3[] _pendingPositions;
        private Tween _entryTween;

        public UserIdleTraceLinePresenter(IAddressableService addressableService, UserIdleTraceLineSettings settings)
        {
            _addressableService = addressableService;
            _settings = settings;
        }

        public void Show(IReadOnlyList<Vector2> pathPoints)
        {
            if (pathPoints == null || pathPoints.Count == 0)
            {
                Hide();
                return;
            }

            _pendingPositions = ToWorldPositions(pathPoints);

            if (IsSameShownPath(_pendingPositions))
            {
                return;
            }

            if (_rootObject == null)
            {
                EnsureMarkersCreated();
                return;
            }

            ApplyPath(_pendingPositions);
        }

        public void Hide()
        {
            _isShowing = false;
            _entryTween?.Kill();
            _entryTween = null;

            if (_rootObject != null)
            {
                _rootObject.SetActive(false);
            }
        }

        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            _isDisposed = true;
            _isShowing = false;
            _entryTween?.Kill();
            _entryTween = null;

            if (_rootObject != null)
            {
                UnityEngine.Object.Destroy(_rootObject);
                _rootObject = null;
            }

            ReleaseSprites();
            _startMarkerObject = null;
            _endMarkerObject = null;
            _startMarkerRenderer = null;
            _endMarkerRenderer = null;
            _dotObjects.Clear();
            _dotRenderers.Clear();
        }

        private void EnsureMarkersCreated()
        {
            if (_isLoading || _isDisposed)
            {
                return;
            }

            CreateMarkersAsync().Forget();
        }

        private async UniTaskVoid CreateMarkersAsync()
        {
            _isLoading = true;

            try
            {
                _starAtlas = await LoadAtlas(_settings.StarAtlasAddress);

                if (_isDisposed || _starAtlas == null)
                {
                    return;
                }

                _startSprite = _starAtlas.GetSprite(_settings.StarSpriteName);

                if (_isDisposed || _startSprite == null)
                {
                    return;
                }

                _endSprite = _startSprite;
                _dotAtlas = _settings.DotAtlasAddress == _settings.StarAtlasAddress
                    ? _starAtlas
                    : await LoadAtlas(_settings.DotAtlasAddress);

                if (_isDisposed || _dotAtlas == null)
                {
                    return;
                }

                _dotSprite = _dotAtlas.GetSprite(_settings.DotSpriteName);

                if (_dotSprite == null)
                {
                    _dotSprite = _startSprite;
                }

                _rootObject = new GameObject(_settings.ObjectName);
                _rootObject.SetActive(false);

                _startMarkerObject = CreateMarkerObject("Start", _startSprite, _settings.StarScale, out _startMarkerRenderer);
                _endMarkerObject = CreateMarkerObject("End", _endSprite, _settings.StarScale, out _endMarkerRenderer);

                if (_pendingPositions != null)
                {
                    ApplyPath(_pendingPositions);
                }
            }
            finally
            {
                _isLoading = false;
            }
        }

        private GameObject CreateMarkerObject(string suffix, Sprite sprite, float scale, out SpriteRenderer renderer)
        {
            GameObject markerObject = new GameObject($"{_settings.ObjectName}_{suffix}");
            markerObject.transform.SetParent(_rootObject.transform, false);
            markerObject.transform.localScale = Vector3.one * scale;
            renderer = markerObject.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = _settings.SortingOrder;
            return markerObject;
        }

        private void ApplyPath(IReadOnlyList<Vector3> positions)
        {
            if (_rootObject == null || positions == null || positions.Count == 0)
            {
                return;
            }

            _isShowing = true;
            _currentPathPositions = positions is Vector3[] pathArray ? (Vector3[])pathArray.Clone() : CopyPositions(positions);

            _rootObject.SetActive(true);
            ApplyMarkerPosition(_startMarkerObject, positions[0]);
            ApplyMarkerPosition(_endMarkerObject, positions[positions.Count - 1]);

            List<Vector3> dotPositions = CalculateDotPositions(positions);
            EnsureDotPoolSize(dotPositions.Count);

            for (int i = 0; i < _dotObjects.Count; i++)
            {
                bool shouldShow = i < dotPositions.Count;
                _dotObjects[i].SetActive(shouldShow);

                if (shouldShow)
                {
                    ApplyMarkerPosition(_dotObjects[i], dotPositions[i]);
                }
            }

            AnimateEntry().Forget();
        }

        private void ApplyMarkerPosition(GameObject markerObject, Vector3 position)
        {
            if (markerObject == null)
            {
                return;
            }

            markerObject.transform.position = position;
        }

        private void EnsureDotPoolSize(int requiredCount)
        {
            while (_dotObjects.Count < requiredCount)
            {
                GameObject dotObject = CreateMarkerObject($"Dot_{_dotObjects.Count}", _dotSprite, _settings.DotScale, out SpriteRenderer renderer);
                dotObject.SetActive(false);
                _dotObjects.Add(dotObject);
                _dotRenderers.Add(renderer);
            }
        }

        private UniTask AnimateEntry()
        {
            float duration = Mathf.Max(0f, _settings.StartEntryDuration);
            _entryTween?.Kill();
            _entryTween = null;

            if (duration <= Mathf.Epsilon)
            {
                ApplyAlpha(_settings.TargetAlpha);
                return UniTask.CompletedTask;
            }

            ApplyAlpha(_settings.StartEntryAlpha);
            float alphaProgress = 0f;
            _entryTween = DOTween.To(
                    () => alphaProgress,
                    value =>
                    {
                        alphaProgress = value;

                        if (!_isDisposed && _rootObject != null && _rootObject.activeSelf)
                        {
                            ApplyAlpha(Mathf.Lerp(_settings.StartEntryAlpha, _settings.TargetAlpha, value));
                        }
                    },
                    1f,
                    duration)
                .SetEase(Ease.Linear)
                .SetUpdate(true)
                .SetLink(_rootObject)
                .OnKill(() =>
                {
                    if (_entryTween != null && !_entryTween.IsActive())
                    {
                        _entryTween = null;
                    }
                });

            return UniTask.CompletedTask;
        }

        private void ApplyAlpha(float alpha)
        {
            SetRendererAlpha(_startMarkerRenderer, alpha);
            SetRendererAlpha(_endMarkerRenderer, alpha);

            for (int i = 0; i < _dotRenderers.Count; i++)
            {
                SetRendererAlpha(_dotRenderers[i], alpha);
            }
        }

        private static void SetRendererAlpha(SpriteRenderer renderer, float alpha)
        {
            if (renderer == null)
            {
                return;
            }

            Color color = renderer.color;
            color.a = alpha;
            renderer.color = color;
        }

        private List<Vector3> CalculateDotPositions(IReadOnlyList<Vector3> positions)
        {
            var result = new List<Vector3>();
            float totalLength = CalculateTotalLength(positions);

            if (totalLength <= Mathf.Epsilon)
            {
                return result;
            }

            float padding = Mathf.Max(0f, _settings.EdgePadding);
            float spacing = Mathf.Max(0.01f, _settings.DotSpacing);
            float distance = padding;
            float lastDistance = totalLength - padding;

            while (distance < lastDistance)
            {
                if (distance > Mathf.Epsilon && totalLength - distance > Mathf.Epsilon)
                {
                    result.Add(GetPositionAlongPath(positions, distance));
                }

                distance += spacing;
            }

            return result;
        }

        private static float CalculateTotalLength(IReadOnlyList<Vector3> positions)
        {
            float totalLength = 0f;

            for (int i = 1; i < positions.Count; i++)
            {
                totalLength += Vector3.Distance(positions[i - 1], positions[i]);
            }

            return totalLength;
        }

        private static Vector3 GetPositionAlongPath(IReadOnlyList<Vector3> positions, float distanceAlongPath)
        {
            if (positions.Count == 0)
            {
                return Vector3.zero;
            }

            if (positions.Count == 1 || distanceAlongPath <= 0f)
            {
                return positions[0];
            }

            float traveled = 0f;

            for (int i = 1; i < positions.Count; i++)
            {
                Vector3 segmentStart = positions[i - 1];
                Vector3 segmentEnd = positions[i];
                float segmentLength = Vector3.Distance(segmentStart, segmentEnd);

                if (segmentLength <= Mathf.Epsilon)
                {
                    continue;
                }

                if (traveled + segmentLength >= distanceAlongPath)
                {
                    float segmentProgress = (distanceAlongPath - traveled) / segmentLength;
                    return Vector3.Lerp(segmentStart, segmentEnd, segmentProgress);
                }

                traveled += segmentLength;
            }

            return positions[positions.Count - 1];
        }

        private bool IsSameShownPath(IReadOnlyList<Vector3> positions)
        {
            if (!_isShowing || _rootObject == null || !_rootObject.activeSelf || positions == null || positions.Count == 0)
            {
                return false;
            }

            if (_currentPathPositions == null || _currentPathPositions.Length != positions.Count)
            {
                return false;
            }

            for (int i = 0; i < positions.Count; i++)
            {
                if (_currentPathPositions[i] != positions[i])
                {
                    return false;
                }
            }

            return true;
        }

        private async UniTask<SpriteAtlas> LoadAtlas(string address)
        {
            if (string.IsNullOrWhiteSpace(address))
            {
                return null;
            }

            return await _addressableService.Load<SpriteAtlas>(address);
        }

        private void ReleaseSprites()
        {
            if (!string.IsNullOrWhiteSpace(_settings.StarAtlasAddress))
            {
                _addressableService.Release(_settings.StarAtlasAddress);
            }

            if (!string.IsNullOrWhiteSpace(_settings.DotAtlasAddress) &&
                _settings.DotAtlasAddress != _settings.StarAtlasAddress)
            {
                _addressableService.Release(_settings.DotAtlasAddress);
            }

            _starAtlas = null;
            _dotAtlas = null;
            _startSprite = null;
            _endSprite = null;
            _dotSprite = null;
        }

        private static Vector3[] CopyPositions(IReadOnlyList<Vector3> positions)
        {
            var copy = new Vector3[positions.Count];

            for (int i = 0; i < positions.Count; i++)
            {
                copy[i] = positions[i];
            }

            return copy;
        }

        private static Vector3[] ToWorldPositions(IReadOnlyList<Vector2> pathPoints)
        {
            var positions = new Vector3[pathPoints.Count];

            for (int i = 0; i < pathPoints.Count; i++)
            {
                positions[i] = new Vector3(pathPoints[i].x, pathPoints[i].y, 0f);
            }

            return positions;
        }
    }
}
