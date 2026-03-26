using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Keiki.Core.Infrastructure.Addressable;
using Keiki.Core.Infrastructure.Addressable.Interfaces;
using Keiki.Data.Configs.Level.Interfaces;
using Keiki.Features.Game.Tracing.Configs;
using UnityEngine;
using UnityEngine.U2D;
using Zenject;

namespace Keiki.Features.Game.Tracing
{
    public class TraceRenderer : MonoBehaviour
    {
        private IAddressableService _addressableService;
        
        private List<LineRenderer> _activeLines = new();
        
        private int _currentLineIndex = -1;
        private int _currentPointCount;
        private ILevelConfig _levelConfig;
        private GameObject _tipObject;
        private SpriteRenderer _tipSpriteRenderer;
        private Vector3? _pendingTipPosition;
        private bool _isTipLoading;
        private TraceTipSettings _tipSettings;


        [Inject]
        private void Construct(IAddressableService addressableService, ILevelConfig levelConfig, TraceTipSettings tipSettings)
        {
            _addressableService = addressableService;
            _levelConfig = levelConfig;
            _tipSettings = tipSettings;
        }

        public void ResetAll()
        {
            HideTip();

            foreach (var line in _activeLines)
            {
                if (line != null)
                {
                    _addressableService.ReleaseInstance(line.gameObject);
                }
            }
            _activeLines.Clear();
            _currentLineIndex = -1;
        }

        public async UniTask StartNewLine()
        {
            HideTip();
            _currentLineIndex++;
            
            var go = await _addressableService.Instantiate(AddressableConstants.TraceLine, transform);
            LineRenderer newLine = go.GetComponent<LineRenderer>();

            newLine.startColor = _levelConfig.Color;
            newLine.endColor = _levelConfig.Color;
            newLine.positionCount = 0;
            newLine.useWorldSpace = true;
            
            _activeLines.Add(newLine);
            _currentPointCount = 0;
        }

        public void ResetCurrentLine()
        {
            if (_currentLineIndex >= 0 && _currentLineIndex < _activeLines.Count)
            {
                _activeLines[_currentLineIndex].positionCount = 0;
                _currentPointCount = 0;
            }

            HideTip();
        }

        public void AddPoints(List<Vector2> pathPoints, int pathIndex, int currentIndex, Vector2 snappedPos)
        {
            if (pathIndex < 0 || pathIndex >= _activeLines.Count)
                return;

            LineRenderer currentLine = _activeLines[pathIndex];
            
            // We draw all points from 0 up to currentIndex, and then add the snapped current position.
            int pointsToDraw = currentIndex + 1; // points from 0 to currentIndex
            currentLine.positionCount = pointsToDraw + 1;

            for (int i = 0; i < pointsToDraw; i++)
            {
                currentLine.SetPosition(i, new Vector3(pathPoints[i].x, pathPoints[i].y, 0));
            }

            currentLine.SetPosition(pointsToDraw, new Vector3(snappedPos.x, snappedPos.y, 0));
            ShowTip(new Vector3(snappedPos.x, snappedPos.y, 0f));
        }


        public void HideTip()
        {
            _pendingTipPosition = null;

            if (_tipObject != null)
            {
                _tipObject.SetActive(false);
            }
        }

        private void OnDestroy()
        {
            ResetAll();

            if (_tipObject != null)
            {
                Destroy(_tipObject);
                _tipObject = null;
                _tipSpriteRenderer = null;
            }
        }

        private void ShowTip(Vector3 position)
        {
            _pendingTipPosition = position;

            if (_tipSpriteRenderer == null)
            {
                EnsureTipCreated();
                return;
            }

            ApplyTipPosition(position);
        }

        private void EnsureTipCreated()
        {
            if (_isTipLoading)
            {
                return;
            }

            CreateTipAsync().Forget();
        }

        private async UniTaskVoid CreateTipAsync()
        {
            _isTipLoading = true;

            try
            {
                SpriteAtlas atlas = await _addressableService.Load<SpriteAtlas>(AddressableConstants.AtlasGameplay);

                if (atlas == null)
                {
                    return;
                }

                Sprite sprite = atlas.GetSprite(_tipSettings.SpriteName);

                if (sprite == null)
                {
                    return;
                }

                _tipObject = new GameObject(_tipSettings.ObjectName);
                _tipObject.transform.SetParent(transform, false);
                _tipSpriteRenderer = _tipObject.AddComponent<SpriteRenderer>();
                _tipSpriteRenderer.sprite = sprite;
                _tipSpriteRenderer.sortingOrder = _tipSettings.SortingOrder;
                _tipObject.transform.localScale = Vector3.one * _tipSettings.Scale;
                _tipObject.SetActive(false);

                if (_pendingTipPosition.HasValue)
                {
                    ApplyTipPosition(_pendingTipPosition.Value);
                }
            }
            finally
            {
                _isTipLoading = false;
            }
        }

        private void ApplyTipPosition(Vector3 position)
        {
            if (_tipObject == null)
            {
                return;
            }

            _tipObject.transform.position = position;
            _tipObject.SetActive(true);
        }
    }
}
