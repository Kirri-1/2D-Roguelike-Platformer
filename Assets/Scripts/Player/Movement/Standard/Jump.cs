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
            cancelMovementEnums.RemoveCancelMovementType(CancelMovementEnums.CancelMovementType.Dash);
            float jumpVelocity = gravity.GravityStrength * gravity.TimeToJumpApex;

            Debug.Log($"calculated={jumpVelocity}, jumpForce cap={jumpForce}");
            jumpVelocity = Mathf.Min(jumpVelocity, jumpForce);

            Vector2 down = gravity.GravityDirection;
            Vector2 lateral = new Vector2(-down.y, down.x);

            Vector2 velocity = playerRb.linearVelocity;
            float lateralSpeed = Vector2.Dot(velocity, lateral);

            playerRb.linearVelocity = (lateral * lateralSpeed) + (down * -jumpVelocity);

            jumpRequested = false;
            playerData.jumpData.jumpStruct.ConsumeCharge();
        }
        public void IncreaseJumpCharge(int amount = 1) => playerData.jumpData.jumpStruct.IncreaseCharge(amount);
        public void ModifyJumpForce(MathEnums.MathOperation modifier, float amount = 1f) => playerData.jumpData.ModifyJumpForce(amount, modifier);
    }
}
