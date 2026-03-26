using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using Keiki.Data.Configs.Level.Interfaces;
using Keiki.Features.Game.Idle.Interfaces;
using Keiki.Features.Game.Interfaces;
using Keiki.Features.Game.Tracing.Interfaces;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

namespace Keiki.Features.Game.Tracing
{
    public class TraceController : MonoBehaviour, IInitializable, ILevelCompletionTrigger, ITraceActivitySource
    {
        [SerializeField] private Camera _camera;
        [SerializeField] private TraceRenderer _renderer;
        [SerializeField] private Transform _shapeTransform;

        private ILevelConfig _levelConfig;
        private List<TracePath> _paths;
        private int _currentPathIndex;
        private ITraceValidator _validator;

        private bool _inputActive;

        public event Action OnLevelCompleted;
        public event Action OnTraceActivity;

        public IReadOnlyList<Vector2> CurrentPathPoints =>
            _paths != null && _currentPathIndex >= 0 && _currentPathIndex < _paths.Count
                ? _paths[_currentPathIndex].Points
                : null;
        
        
        private void Awake()
        {
            if (_camera == null)
            {
                _camera = Camera.main;
            }
        }

        [Inject]
        private void Construct(ILevelConfig levelConfig)
        {
            _levelConfig = levelConfig;
        }

        public void Initialize()
        {
            _validator ??= new TraceValidator();
            
            if (_levelConfig.Paths != null)
            {
                var allPathsPoints = _levelConfig.Paths.Select(p => p.Points);
                _paths = allPathsPoints.Select(p => new TracePath(p.ToList())).ToList();
            }

            _currentPathIndex = 0;
            _renderer.ResetAll();
            
            if (_paths != null && _paths.Count > 0)
            {
                _validator.SetPath(_paths[_currentPathIndex]);
                _renderer.StartNewLine().Forget();
            }
        }

        private void Update()
        {
            HandleInput();
        }

        private void HandleInput()
        {
            if (_paths == null || _currentPathIndex >= _paths.Count) return;

            var pointer = Pointer.current;

            if (pointer == null) return;

            Vector2 screenPos = pointer.position.ReadValue();
            bool pressed = pointer.press.isPressed;
            bool wasPressedThisFrame = pointer.press.wasPressedThisFrame;
            bool wasReleasedThisFrame = pointer.press.wasReleasedThisFrame;

            if (wasPressedThisFrame)
            {
                var pos = GetWorldPos(screenPos);

                if (_validator.TryStart(pos))
                {
                    OnTraceActivity?.Invoke();
                    _inputActive = true;
                    _renderer.ResetCurrentLine();
                    _renderer.AddPoints(_paths[_currentPathIndex].Points, _currentPathIndex, 0, pos);
                }
            }

            if (pressed && _inputActive)
            {
                OnTraceActivity?.Invoke();
                var pos = GetWorldPos(screenPos);

                _validator.UpdatePosition(pos);

                if (_validator.IsTracing)
                {
                    var snapped = _validator.GetSnappedPosition(pos);
                    _renderer.AddPoints(_paths[_currentPathIndex].Points, _currentPathIndex, _paths[_currentPathIndex].CurrentIndex, snapped);
                }
                else
                {
                    _renderer.HideTip();
                }

                if (_paths[_currentPathIndex].IsCompleted)
                {
                    _renderer.AddPoints(_paths[_currentPathIndex].Points, _currentPathIndex, _paths[_currentPathIndex].CurrentIndex, _paths[_currentPathIndex].Points.Last());
                    _renderer.HideTip();
                    CompletePath();
                }
            }

            if (wasReleasedThisFrame)
            {
                if (_inputActive)
                {
                    _inputActive = false;
                    if (!_paths[_currentPathIndex].IsCompleted)
                    {
                        _validator.Reset();
                        _renderer.ResetCurrentLine();
                        _renderer.HideTip();
                    }
                }
            }
        }

        private Vector3 GetWorldPos(Vector3 screenPos)
        {
            var world = _camera.ScreenToWorldPoint(screenPos);
            world.z = 0;
            return world;
        }

        private void CompletePath()
        {
            _inputActive = false;
            _currentPathIndex++;

            if (_currentPathIndex < _paths.Count)
            {
                _validator.SetPath(_paths[_currentPathIndex]);
                _renderer.StartNewLine().Forget();
            }
            else CompleteAll();
        }

        private void CompleteAll()
        {
            Debug.Log("ALL TRACES COMPLETE");
            _inputActive = false;
            _renderer.HideTip();
            OnLevelCompleted?.Invoke();
        }
    }
}
