using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using Zenject;

namespace _Project.Controls
{
    /// <summary>
    /// Finger or mouse from the "Hole" action map. Control is relative: the hole repeats the way of the finger and
    /// never hides under it.
    /// </summary>
    public sealed class PointerHoleInput : IHoleInput, IInitializable, ITickable, IDisposable
    {
        private const string MapName = "Hole";

        private readonly InputActionMap _map;
        private readonly InputAction _press;
        private readonly InputAction _position;

        private Vector2 _last;
        private bool _isDragging;

        public PointerHoleInput(InputActionAsset actions)
        {
            _map = actions.FindActionMap(MapName, true);
            _press = _map.FindAction("Press", true);
            _position = _map.FindAction("Position", true);
        }

        public bool Pressed { get; private set; }

        public Vector2 Drag { get; private set; }

        public void Initialize() => _map.Enable();

        public void Dispose() => _map.Disable();

        public void Tick()
        {
            Vector2 position = _position.ReadValue<Vector2>();
            bool isDown = _press.IsPressed();
            Pressed = isDown && !_isDragging && _press.WasPressedThisFrame() && !IsOverButton();
            Drag = _isDragging && isDown ? position - _last : Vector2.zero;
            _isDragging = isDown && (_isDragging || Pressed);
            _last = position;
        }

        private static bool IsOverButton() => EventSystem.current.IsPointerOverGameObject();
    }
}
