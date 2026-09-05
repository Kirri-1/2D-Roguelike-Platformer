using UnityEngine;
using UnityEngine.InputSystem;
using Systems.Gravity;
namespace Player.Movement.AdditionalAbilities.WallAbilities.Hold
{
    public class WallHold : AbstractWallComponent, IGravityDisabler
    {
        InputAction holdAction;
        bool wallGrabRequested = false;

        [SerializeField]
        float climbSpeed = 5f; //MAKE THIS A STRUCT USING STATBUFFS (but no MovementStruct as it doesn't require charges)
        [SerializeField]
        float staminaDrainPerSecond = 10f; //TODO: tune this to a sensible value

        protected override void Awake()
        {
            base.Awake();
            holdAction = inputManager.PlayerInput.Player.WallGrab;
        }

        private void OnEnable()
        {
            holdAction.Enable();
            holdAction.performed += OnHoldPerformed;
            holdAction.canceled += OnHoldCanceled;
        }

        private void OnDisable()
        {
            holdAction.Disable();
            holdAction.performed -= OnHoldPerformed;
            holdAction.canceled -= OnHoldCanceled;
        }

        void OnHoldPerformed(InputAction.CallbackContext _) => wallGrabRequested = true;

        void OnHoldCanceled(InputAction.CallbackContext _)
        {
            wallGrabRequested = false;
            ExitHold();
        }

        protected override void Update()
        {
            base.Update();
            if (!holdAction.IsPressed())
                wallGrabRequested = false;
        }

        private void FixedUpdate()
        {
            if (!wallGrabRequested || currentWall == null || !playerData.staminaData.HasStamina())
            {
                if (IsCorrectWallState(WallStateComponent.WallStateType.Hold))
                    ExitHold();
                return;
            }

            WallGrab();
        }

        void WallGrab()
        {
            if (!IsCorrectWallState(WallStateComponent.WallStateType.Hold))
            {
                wallState.SetWallState(WallStateComponent.WallStateType.Hold);
                gravity.AddGravityDisabler(this);
            }

            Vector2 input = abilityAction.ReadValue<Vector2>();
            playerRb.linearVelocity = new Vector2(0f, input.y * climbSpeed);

            float drain = staminaDrainPerSecond * Time.fixedDeltaTime;
            playerData.staminaData.staminaStruct.ConsumeCharge((int)drain);

            if (!playerData.staminaData.HasStamina())
                wallState.SetWallState(WallStateComponent.WallStateType.Sliding);
        }

        void ExitHold()
        {
            gravity.RemoveGravityDisabler(this);
            if (IsCorrectWallState(WallStateComponent.WallStateType.Hold))
                wallState.ResetWallState();
        }
    }
}