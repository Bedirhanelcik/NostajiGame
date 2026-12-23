using System;

namespace NostaljiKapisi.Logic.Platformer
{
    /// <summary>Jump-feel tuning (filled from the PlayerMovementConfig ScriptableObject in Unity).</summary>
    [Serializable]
    public sealed class JumpAssistSettings
    {
        /// <summary>Seconds after walking off a ledge during which a jump still counts.</summary>
        public float CoyoteTime = 0.1f;
        /// <summary>Seconds a jump press is remembered before landing.</summary>
        public float JumpBufferTime = 0.1f;
        /// <summary>Upward velocity is multiplied by this when jump is released while rising (variable height).</summary>
        public float JumpCutMultiplier = 0.5f;
    }

    /// <summary>
    /// Coyote time + jump buffering + variable jump height. Engine-agnostic: the Unity
    /// PlayerController calls Tick every FixedUpdate and applies the returned decisions.
    /// </summary>
    public sealed class JumpAssist
    {
        readonly JumpAssistSettings _settings;
        float _timeSinceGrounded = float.PositiveInfinity;
        float _timeSincePressed = float.PositiveInfinity;
        bool _isJumping;

        public JumpAssist(JumpAssistSettings settings)
        {
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        }

        public bool IsJumping => _isJumping;

        /// <summary>Call when the jump button goes down (from Update, so presses are never lost).</summary>
        public void PressJump() { _timeSincePressed = 0f; }

        /// <returns>True when a jump should start this tick.</returns>
        public bool Tick(float deltaTime, bool grounded, float verticalVelocity)
        {
            if (grounded && verticalVelocity <= 0f)
            {
                _timeSinceGrounded = 0f;
                _isJumping = false;
            }
            else
            {
                _timeSinceGrounded += deltaTime;
            }

            bool buffered = _timeSincePressed <= _settings.JumpBufferTime;
            bool canJump = !_isJumping && _timeSinceGrounded <= _settings.CoyoteTime;

            _timeSincePressed += deltaTime;

            if (buffered && canJump)
            {
                _isJumping = true;
                _timeSincePressed = float.PositiveInfinity;
                _timeSinceGrounded = float.PositiveInfinity;
                return true;
            }
            return false;
        }

        /// <summary>New vertical velocity when the jump button is released.</summary>
        public float OnJumpReleased(float verticalVelocity) =>
            _isJumping && verticalVelocity > 0f ? verticalVelocity * _settings.JumpCutMultiplier : verticalVelocity;

        public void Reset()
        {
            _timeSinceGrounded = float.PositiveInfinity;
            _timeSincePressed = float.PositiveInfinity;
            _isJumping = false;
        }
    }
}
