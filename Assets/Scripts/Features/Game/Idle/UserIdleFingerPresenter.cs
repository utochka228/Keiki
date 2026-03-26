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
    public class UserIdleFingerPresenter : IDisposable
    {
        private readonly IAddressableService _addressableService;
        private readonly UserIdleFingerSettings _settings;

        private GameObject _fingerObject;
        private SpriteRenderer _spriteRenderer;
        private Sequence _moveSequence;
        private Tween _fadeTween;
        private bool _isDisposed;
        private bool _isLoading;
        private bool _isShowing;
        private Vector3[] _currentPathPositions;
        private Vector3[] _pendingPositions;

        public UserIdleFingerPresenter(IAddressableService addressableService, UserIdleFingerSettings settings)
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

            if (IsSameAnimatedPath(_pendingPositions))
            {
                return;
            }

            if (_spriteRenderer == null)
            {
                EnsureFingerCreated();
                return;
            }

            ApplyPath(_pendingPositions);
        }

        public void Hide()
        {
            _isShowing = false;
            _moveSequence?.Kill();
            _moveSequence = null;
            _fadeTween?.Kill();
            _fadeTween = null;

            if (_spriteRenderer == null)
            {
                return;
            }

            _fadeTween = _spriteRenderer.DOFade(0f, _settings.FadeDuration)
                .SetLink(_fingerObject)
                .OnComplete(() => _fingerObject.SetActive(false));
        }

        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            _isDisposed = true;
            _moveSequence?.Kill();
            _fadeTween?.Kill();

            if (_fingerObject != null)
            {
                UnityEngine.Object.Destroy(_fingerObject);
                _fingerObject = null;
                _spriteRenderer = null;
            }
        }

        private void EnsureFingerCreated()
        {
            if (_isLoading || _isDisposed)
            {
                return;
            }

            CreateFingerAsync().Forget();
        }

        private async UniTaskVoid CreateFingerAsync()
        {
            _isLoading = true;

            try
            {
                SpriteAtlas atlas = await _addressableService.Load<SpriteAtlas>(_settings.AtlasAddress);

                if (_isDisposed || atlas == null)
                {
                    return;
                }

                Sprite sprite = atlas.GetSprite(_settings.SpriteName);

                if (sprite == null)
                {
                    return;
                }

                _fingerObject = new GameObject(_settings.ObjectName);
                _spriteRenderer = _fingerObject.AddComponent<SpriteRenderer>();
                _spriteRenderer.sprite = sprite;
                _spriteRenderer.sortingOrder = _settings.SortingOrder;
                _fingerObject.transform.localScale = Vector3.one * _settings.Scale;
                _fingerObject.SetActive(false);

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

        private void ApplyPath(IReadOnlyList<Vector3> positions)
        {
            if (_fingerObject == null || _spriteRenderer == null || positions == null || positions.Count == 0)
            {
                return;
            }

            _moveSequence?.Kill();
            _fadeTween?.Kill();
            _fadeTween = null;
            _isShowing = true;

            Vector3 startPosition = positions[0];
            _currentPathPositions = positions is Vector3[] pathArray ? (Vector3[])pathArray.Clone() : CopyPositions(positions);

            _fingerObject.SetActive(true);
            _fingerObject.transform.position = startPosition;
            Color color = _spriteRenderer.color;
            color.a = _settings.Alpha;
            _spriteRenderer.color = color;

            _moveSequence = DOTween.Sequence().SetLink(_fingerObject);
            _moveSequence.AppendInterval(_settings.StartDelay);

            if (positions.Count == 1)
            {
                _moveSequence.AppendInterval(_settings.SinglePointDelay);
            }
            else
            {
                AppendPathMoves(_moveSequence, positions);
            }

            _moveSequence.AppendInterval(_settings.LoopDelay);
            _moveSequence.SetLoops(-1, LoopType.Restart);
        }

        private bool IsSameAnimatedPath(IReadOnlyList<Vector3> positions)
        {
            if (!_isShowing || _moveSequence == null || !_moveSequence.IsActive() || positions == null || positions.Count == 0)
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

        private static Vector3[] ToWorldPositions(IReadOnlyList<Vector2> pathPoints)
        {
            var positions = new Vector3[pathPoints.Count];

            for (int i = 0; i < pathPoints.Count; i++)
            {
                positions[i] = new Vector3(pathPoints[i].x, pathPoints[i].y, 0f);
            }

            return positions;
        }

        private void AppendPathMoves(Sequence sequence, IReadOnlyList<Vector3> positions)
        {
            Vector3 previousPoint = positions[0];
            bool hasMove = false;

            for (int i = 1; i < positions.Count; i++)
            {
                Vector3 nextPoint = positions[i];
                float distance = Vector3.Distance(previousPoint, nextPoint);

                if (distance <= Mathf.Epsilon)
                {
                    continue;
                }

                float duration = Mathf.Max(_settings.MinSegmentDuration, distance / _settings.MoveSpeed);
                sequence.Append(_fingerObject.transform.DOMove(nextPoint, duration).SetEase(Ease.Linear));
                previousPoint = nextPoint;
                hasMove = true;
            }

            if (!hasMove)
            {
                sequence.AppendInterval(_settings.SinglePointDelay);
            }
        }

        private static Vector3[] CopyPositions(IReadOnlyList<Vector3> positions)
        {
            var result = new Vector3[positions.Count];

            for (int i = 0; i < positions.Count; i++)
            {
                result[i] = positions[i];
            }

            return result;
        }
    }
}
