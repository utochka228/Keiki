using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Keiki.Core.Infrastructure.Addressable;
using Keiki.Core.Infrastructure.Addressable.Interfaces;
using Keiki.Data.Configs.Level.Interfaces;
using UnityEngine;
using Zenject;

namespace Keiki.Features.Game.Tracing
{
    public class TraceRenderer : MonoBehaviour
    {
        private IAddressableService _addressableService;
        
        private List<LineRenderer> _activeLines = new List<LineRenderer>();
        
        private int _currentLineIndex = -1;
        private int _currentPointCount;
        private ILevelConfig _levelConfig;

        private const float MinDistance = 0.05f;

        [Inject]
        private void Construct(IAddressableService addressableService, ILevelConfig levelConfig)
        {
            _addressableService = addressableService;
            _levelConfig = levelConfig;
        }

        public void ResetAll()
        {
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
        }

        public void AddPoint(Vector3 worldPos)
        {
            if (_currentLineIndex < 0 || _currentLineIndex >= _activeLines.Count)
                return;

            LineRenderer currentLine = _activeLines[_currentLineIndex];

            if (_currentPointCount > 0)
            {
                float dist = Vector3.Distance(currentLine.GetPosition(_currentPointCount - 1), worldPos);
                if (dist < MinDistance)
                    return;
            }

            currentLine.positionCount++;
            currentLine.SetPosition(_currentPointCount, worldPos);
            _currentPointCount++;
        }

        private void OnDestroy()
        {
            ResetAll();
        }
    }
}
