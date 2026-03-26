using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Keiki.Core.Infrastructure.Addressable.Interfaces;
using Keiki.Features.Game.Idle.Configs;
using UnityEngine;

namespace Keiki.Features.Game.Idle
{
    public class UserIdleTraceLinePresenter : IDisposable
    {
        private readonly IAddressableService _addressableService;
        private readonly UserIdleTraceLineSettings _settings;

        private GameObject _tipInstance;
        private LineRenderer _tipLine;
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

            if (_tipLine == null)
            {
                EnsureTipCreated();
                return;
            }

            ApplyPath(_pendingPositions);
        }

        public void Hide()
        {
            _isShowing = false;
            _entryTween?.Kill();
            _entryTween = null;

            if (_tipLine != null)
            {
                _tipLine.enabled = false;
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

            if (_tipInstance != null)
            {
                _addressableService.ReleaseInstance(_tipInstance);
                _tipInstance = null;
                _tipLine = null;
            }
        }

        private void EnsureTipCreated()
        {
            if (_isLoading || _isDisposed)
            {
                return;
            }

            CreateTipAsync().Forget();
        }

        private async UniTaskVoid CreateTipAsync()
        {
            _isLoading = true;

            try
            {
                _tipInstance = await _addressableService.Instantiate(_settings.TraceLineAddress);

                if (_isDisposed)
                {
                    if (_tipInstance != null)
                    {
                        _addressableService.ReleaseInstance(_tipInstance);
                        _tipInstance = null;
                    }

                    return;
                }

                _tipLine = _tipInstance.GetComponent<LineRenderer>();

                if (_tipLine == null)
                {
                    _addressableService.ReleaseInstance(_tipInstance);
                    _tipInstance = null;
                    return;
                }

                _tipLine.useWorldSpace = true;
                _tipLine.sortingOrder = _settings.SortingOrder;
                _tipLine.enabled = false;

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

        private UniTask AnimateEntry(LineRenderer tipLine)
        {
            if (tipLine == null)
            {
                return UniTask.CompletedTask;
            }

            var duration = Mathf.Max(0f, _settings.StartEntryDuration);
            _entryTween?.Kill();
            _entryTween = null;

            if (duration <= Mathf.Epsilon)
            {
                ApplyGradientAlpha(tipLine, 1f);
                return UniTask.CompletedTask;
            }

            ApplyGradientAlpha(tipLine, 0f);
            var alphaProgress = 0f;
            _entryTween = DOTween.To(
                    () => alphaProgress,
                    value =>
                    {
                        alphaProgress = value;

                        if (!_isDisposed && tipLine != null && tipLine.enabled)
                        {
                            ApplyGradientAlpha(tipLine, value);
                        }
                    },
                    1f,
                    duration)
                .SetEase(Ease.Linear)
                .SetUpdate(true)
                .SetLink(_tipInstance)
                .OnKill(() =>
                {
                    if (_entryTween != null && !_entryTween.IsActive())
                    {
                        _entryTween = null;
                    }
                });

            return UniTask.CompletedTask;
        }

        private void ApplyPath(IReadOnlyList<Vector3> positions)
        {
            if (_tipLine == null || positions == null || positions.Count == 0)
            {
                return;
            }

            _isShowing = true;
            _currentPathPositions = positions is Vector3[] pathArray ? (Vector3[])pathArray.Clone() : CopyPositions(positions);
            _tipLine.positionCount = positions.Count;

            for (int i = 0; i < positions.Count; i++)
            {
                _tipLine.SetPosition(i, positions[i]);
            }

            _tipLine.enabled = true;

            AnimateEntry(_tipLine).Forget();
        }

        private bool IsSameShownPath(IReadOnlyList<Vector3> positions)
        {
            if (!_isShowing || _tipLine == null || !_tipLine.enabled || positions == null || positions.Count == 0)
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

        private void ApplyGradientAlpha(LineRenderer tipLine, float progress)
        {
            var sourceGradient = CloneGradient(tipLine.colorGradient);
            var sourceAlphaKeys = sourceGradient.alphaKeys;
            var alphaKeys = new GradientAlphaKey[sourceAlphaKeys.Length];

            for (int i = 0; i < sourceAlphaKeys.Length; i++)
            {
                alphaKeys[i] = new GradientAlphaKey(
                    Mathf.Lerp(_settings.StartEntryAlpha, _settings.TargetAlpha, progress),
                    sourceAlphaKeys[i].time);
            }

            var gradient = new Gradient();
            gradient.SetKeys(sourceGradient.colorKeys, alphaKeys);
            gradient.mode = sourceGradient.mode;
            tipLine.colorGradient = gradient;
        }

        private static Gradient CloneGradient(Gradient source)
        {
            var gradient = new Gradient();
            gradient.SetKeys(source.colorKeys, source.alphaKeys);
            gradient.mode = source.mode;
            return gradient;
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
