using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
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
        private Vector3[] _pendingPositions;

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

            if (_tipLine == null)
            {
                EnsureTipCreated();
                return;
            }

            ApplyPath(_pendingPositions);
        }

        public void Hide()
        {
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

        private void ApplyPath(IReadOnlyList<Vector3> positions)
        {
            if (_tipLine == null || positions == null || positions.Count == 0)
            {
                return;
            }

            _tipLine.positionCount = positions.Count;

            for (int i = 0; i < positions.Count; i++)
            {
                _tipLine.SetPosition(i, positions[i]);
            }

            _tipLine.enabled = true;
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
