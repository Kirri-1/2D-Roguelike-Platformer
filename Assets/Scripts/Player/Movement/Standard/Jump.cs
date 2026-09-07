using UnityEngine;
using UnityEngine.InputSystem;
using Player.Movement.SharedProperties;
using Level.Rules;
using Player.Movement.Core;
using Player.Movement.Structs;
using ProjectSystems.MathEnums;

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
        }

        private void FixedUpdate()
        {
            if (!jumpRequested)
                return;

            var levelData = LevelRulesScript.Instance.MovementStruct().jumpData;

            if (!CanJump(levelData))
                return;


            float jumpForce = Mathf.Min(playerData.jumpData.TotalJumpForce(), levelData.JumpForce);
            HandleJump(jumpForce);
            jumpRequested = false;
        }

        bool CanJump(JumpData levelData)
        {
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

        void HandleJump(float jumpForce)
        {
            cancelMovementEnums.RemoveCancelMovementType(CancelMovementEnums.CancelMovementType.Dash);
            float jumpVelocity = Mathf.Sqrt(
                (gravity.GravityStrength * gravity.TimeToJumpApex) * jumpForce
            );

            Vector2 down = gravity.GravityDirection;
            Vector2 lateral = new Vector2(-down.y, down.x);

            Vector2 velocity = playerRb.linearVelocity;
            float lateralSpeed = Vector2.Dot(velocity, lateral);

            playerRb.linearVelocity = (lateral * lateralSpeed) + (down * -jumpVelocity);

            playerData.jumpData.jumpStruct.ConsumeCharge();
        }

        public void IncreaseJumpCharge(int amount = 1) => playerData.jumpData.jumpStruct.IncreaseCharge(amount);
        public void ModifyJumpForce(MathEnums.MathOperation modifier, float amount = 1f) => playerData.jumpData.ModifyJumpForce(amount, modifier);
    }
}
