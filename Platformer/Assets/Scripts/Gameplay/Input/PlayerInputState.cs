using UnityEngine;

namespace VVK.Gameplay.Input
{
    public readonly struct PlayerInputState
    {
        public static PlayerInputState Empty { get; } = new PlayerInputState(
            Vector2.zero,
            Vector2.zero,
            false,
            false,
            false,
            false,
            false,
            false,
            false,
            false,
            false,
            false,
            false);

        public Vector2 Move { get; }
        public Vector2 Look { get; }

        public bool JumpPressed { get; }
        public bool RunHeld { get; }
        public bool DashPressed { get; }
        public bool HoverHeld { get; }

        public bool TeleportPressed { get; }
        public bool TeleportHeld { get; }
        public bool TeleportReleased { get; }
        public bool TeleportCancelled { get; }

        public bool AnchorPressed { get; }
        public bool ExplosionPressed { get; }

        public bool PausePressed { get; }

        public PlayerInputState(
            Vector2 move,
            Vector2 look,
            bool jumpPressed,
            bool runHeld,
            bool dashPressed,
            bool hoverHeld,
            bool teleportPressed,
            bool teleportHeld,
            bool teleportReleased,
            bool teleportCancelled,
            bool anchorPressed,
            bool explosionPressed,
            bool pausePressed)
        {
            Move = move;
            Look = look;

            JumpPressed = jumpPressed;
            RunHeld = runHeld;
            DashPressed = dashPressed;
            HoverHeld = hoverHeld;

            TeleportPressed = teleportPressed;
            TeleportHeld = teleportHeld;
            TeleportReleased = teleportReleased;
            TeleportCancelled = teleportCancelled;

            AnchorPressed = anchorPressed;
            ExplosionPressed = explosionPressed;

            PausePressed = pausePressed;
        }
    }
}