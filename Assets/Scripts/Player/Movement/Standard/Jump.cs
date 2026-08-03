using UnityEngine;
using UnityEngine.InputSystem;
using DebugN;
using Player.Movement.SharedProperties;
using Level.Rules;
using Player.Movement.Core;
using Player.Movement.Structs;

namespace Player.Movement.Standard
{
    public class Jump : AbstractPlayerAbilities
    {
        InputAction jumpAction;

        public bool jumpRequested = false;

        CancelMovementEnums.CancelMovementType jumpDisabler =
            CancelMovementEnums.CancelMovementType.Attack |
            CancelMovementEnums.CancelMovementType.Stun |
            CancelMovementEnums.CancelMovementType.Knockback |
            CancelMovementEnums.CancelMovementType.Jump |
            CancelMovementEnums.CancelMovementType.Cutscene;

        protected override void Awake()
        {
            base.Awake();
            jumpAction = inputManager.PlayerInput.Player.Jump;
        }

        void Update()
        {
            if (jumpAction.triggered && !jumpRequested)
            {
                jumpRequested = true;
                return;
            }

            if (jumpAction.WasReleasedThisFrame() && playerRb.linearVelocity.y > 0 && !gravity.JumpCut)
                gravity.SetJumpCut(true);

            if (playerRb.linearVelocity.y <= 0 && gravity.JumpCut)
                gravity.SetJumpCut(false);

            ResetJump();
        }

        private void FixedUpdate()
        {
            var levelData = LevelRulesScript.Instance.MovementStruct().jumpData;

            if (!CanJump(levelData))
                return;

            
            float jumpForce = Mathf.Min(playerData.jumpData.TotalJumpForce(), levelData.JumpForce);
            JumpVoid(jumpForce);
            jumpRequested = false;
        }

        bool CanJump(JumpData levelData)
        {
            if (!jumpRequested)
                return false;
            if (!playerData.jumpData.jumpStruct.CanUseAbility(levelData.jumpStruct.MaxCharges))
            {
                jumpRequested = false;
                return false;
            }
            if (cancelMovementEnums.HasAnyFlags(jumpDisabler))
            {
                jumpRequested = false;
                return false;
            }
            return true;
        }

        void JumpVoid(float jumpForce)
        {
            // Removes Dash cancel flag to allow wave dashing. Jump intentionally interrupts dash
            cancelMovementEnums.RemoveCancelMovementType(CancelMovementEnums.CancelMovementType.Dash);

            float jumpVelocity = gravity.GravityStrength * gravity.TimeToJumpApex;
            Debug.Log($"calculated={jumpVelocity}, jumpForce cap={jumpForce}");
            jumpVelocity = Mathf.Min(jumpVelocity, jumpForce);

            playerRb.linearVelocity = new Vector2(playerRb.linearVelocity.x, jumpVelocity);

            jumpRequested = false;
            playerData.jumpData.jumpStruct.ConsumeCharge();
        }

        void ResetJump()
        {
            if (groundCheck.isGrounded)
                playerData.jumpData.jumpStruct.ResetCharges();
        }
        public void IncreaseJumpCharge(int amount = 1) => playerData.jumpData.jumpStruct.IncreaseCharge(amount);
        public void ModifyJumpForce(MathEnums.MathOperation modifier, float amount = 1f) => playerData.jumpData.ModifyJumpForce(amount, modifier);
    }
}
