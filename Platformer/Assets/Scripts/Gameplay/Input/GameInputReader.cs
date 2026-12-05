using System;
using UnityEngine;
using Zenject;

namespace VVK.Gameplay.Input
{
    public sealed class GameInputReader : IPlayerInputReader, IInitializable, ITickable, IDisposable
    {
        private GameInputActions _actions;
        private PlayerInputState _state = PlayerInputState.Empty;

        public void Initialize()
        {
            _actions = new GameInputActions();
            _actions.Player.Enable();
        }

        public void Tick()
        {
            if (_actions == null)
            {
                _state = PlayerInputState.Empty;
                return;
            }

            Vector2 move = _actions.Player.Move.ReadValue<Vector2>();
            Vector2 look = _actions.Player.Look.ReadValue<Vector2>();

            _state = new PlayerInputState(
                move,
                look,
                _actions.Player.Jump.WasPressedThisFrame(),
                _actions.Player.Run.IsPressed(),
                _actions.Player.Dash.WasPressedThisFrame(),
                _actions.Player.Hover.IsPressed(),
                _actions.Player.Teleport.WasPressedThisFrame(),
                _actions.Player.Teleport.IsPressed(),
                _actions.Player.Teleport.WasReleasedThisFrame(),
                _actions.Player.CancelTeleport.WasPressedThisFrame(),
                _actions.Player.Anchor.WasPressedThisFrame(),
                _actions.Player.Explosion.WasPressedThisFrame(),
                _actions.Player.Pause.WasPressedThisFrame());
        }

        public PlayerInputState Read()
        {
            return _state;
        }

        public void Dispose()
        {
            if (_actions == null)
            {
                return;
            }

            _actions.Player.Disable();
            _actions.Dispose();
            _actions = null;
        }
    }
}