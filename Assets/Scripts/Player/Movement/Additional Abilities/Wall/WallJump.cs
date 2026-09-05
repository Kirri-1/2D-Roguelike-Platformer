using UnityEngine;
using UnityEngine.InputSystem;
namespace Player.Movement.AdditionalAbilities.WallAbilities.Jump
{
    public class WallJump : AbstractWallComponent
    {
        [SerializeField]
        float wallJumpForce = 15f;
        [SerializeField]
        float staminaCost = 10f; //TODO: tune this to a sensible value
        [SerializeField]
        float inputLockoutDuration = 0.2f; //seconds movement input is ignored after launch

        bool wallJumpRequested;
        InputAction jumpAction;

        public bool InputLocked => Time.time < lockoutEndTime;
        float lockoutEndTime;

        protected override void Awake()
        {
            base.Awake();
            jumpAction = inputManager.PlayerInput.Player.Jump;
        }

        private void OnEnable()
        {
            jumpAction.Enable();
            jumpAction.performed += OnJumpPerformed;
        }

        private void OnDisable()
        {
            jumpAction.Disable();
            jumpAction.performed -= OnJumpPerformed;
        }

        void OnJumpPerformed(InputAction.CallbackContext _) => wallJumpRequested = true;

        private void FixedUpdate()
        {
            if (!wallJumpRequested)
                return;

            wallJumpRequested = false;

            if (currentWall == null)
                return;
            if (!IsCorrectWallState(WallStateComponent.WallStateType.Hold, WallStateComponent.WallStateType.Sliding))
                return;
            if (!playerData.staminaData.HasStamina())
                return;

            HandleWallJump();
        }

        void HandleWallJump()
        {
            wallState.SetWallState(WallStateComponent.WallStateType.Jump);

            Vector2 inputDirection = abilityAction.ReadValue<Vector2>();
            bool pressingAwayFromWall = Vector2.Dot(inputDirection, wallNormal) > 0;

            Vector2 launchDirection = pressingAwayFromWall
                ? (wallNormal + Vector2.up).normalized
                : Vector2.up;

            playerRb.linearVelocity = Vector2.zero;
            playerRb.AddForce(launchDirection * wallJumpForce, ForceMode2D.Impulse);

            playerData.staminaData.staminaStruct.ConsumeCharge((int)staminaCost);

            lockoutEndTime = Time.time + inputLockoutDuration;

            wallState.ResetWallState();
        }
    }
}