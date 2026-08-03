using Level.Rules;
using Player.Movement.SharedProperties;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using Player.Data;
using Player.InputManagerN;
using Player.Movement.Core;
using Systems.Gravity;

namespace Player.Movement.DashN
{
    public class Dash : AbstractPlayerAbilities, IGravityDisabler
    {
        InputAction dashAction;
        InputAction moveAction;

        bool dashRequested = false;

        Coroutine dashCoroutine;

        CancelMovementEnums.CancelMovementType dashDisabler =
            CancelMovementEnums.CancelMovementType.Jump |
            CancelMovementEnums.CancelMovementType.Blink |
            CancelMovementEnums.CancelMovementType.Attack |
            CancelMovementEnums.CancelMovementType.Stun |
            CancelMovementEnums.CancelMovementType.Knockback |
            CancelMovementEnums.CancelMovementType.Dash |
            CancelMovementEnums.CancelMovementType.Cutscene;

        protected override void Awake()
        {
            base.Awake();
            dashAction = inputManager.PlayerInput.Player.Dash;
            moveAction = inputManager.PlayerInput.Player.Movement;
        }

        private void Update()
        {
            if (dashAction.triggered)
            {
                dashRequested = true;
                return;
            }
            if(groundCheck.isGrounded && playerData.dashData.dashStruct.CurrentCharge != 0)
                ResetDash();
        }
        private void FixedUpdate()
        {
            if (!CanDash())
                return;
            DashVoid();
            dashRequested = false;
        }
       
        void DashVoid()
        {
            cancelMovementEnums.AddCancelMovementType(CancelMovementEnums.CancelMovementType.Dash);
            if (dashCoroutine != null)
            {
                StopCoroutine(dashCoroutine);
            }
            var levelData = LevelRulesScript.Instance.MovementStruct().dashData;
            float dashSpeed = Mathf.Min(playerData.dashData.TotalSpeed(), levelData.DashSpeed);
            float dashDuration = Mathf.Min(playerData.dashData.TotalDuration(), levelData.DashDuration);
            dashCoroutine = StartCoroutine(DashCoroutine(dashSpeed, dashDuration));
            playerData.dashData.dashStruct.ConsumeCharge();
        }

        void ResetDash()
        {
            if (groundCheck.isGrounded)
            {
                playerData.dashData.dashStruct.ResetCharges();
            }
        }

        bool CanDash()
        {
            if (!dashRequested)
                return false;

            if (!playerData.dashData.dashStruct.CanUseAbility(LevelRulesScript.Instance.MovementStruct().dashData.MaxCharges()))
            {
                dashRequested = false;
                return false;
            }

            if (cancelMovementEnums.HasAnyFlags(dashDisabler))
            {
                dashRequested = false;
                return false;
            }
            return true;
        }
        public IEnumerator DashCoroutine(float dashSpeed, float dashDuration)
        {
            gravity.AddGravityDisabler(this);
            Vector2 dashDirection = moveAction.ReadValue<Vector2>();
            if (dashDirection == Vector2.zero) dashDirection = Vector2.right;
            dashDirection = dashDirection.normalized;

            float elapsed = 0f;
            while (elapsed < dashDuration)
            {
                if ((cancelMovementEnums.cancelMovementType & CancelMovementEnums.CancelMovementType.Dash) == 0)
                {
                    Debug.Log("Dash cancelled");
                    gravity.RemoveGravityDisabler(this);
                    yield break;
                }
                playerRb.linearVelocity = dashDirection * dashSpeed;
                elapsed += Time.fixedDeltaTime;
                yield return new WaitForFixedUpdate();
            }

            float gravityDir = playerRb.gravityScale >= 0 ? playerRb.gravityScale : 1f; //TO DO: Fix this to use Gravity Component
            if (dashDirection.y * gravityDir > 0)
                playerRb.linearVelocity = new Vector2(playerRb.linearVelocity.x, 0);

            cancelMovementEnums.RemoveCancelMovementType(CancelMovementEnums.CancelMovementType.Dash);
            gravity.RemoveGravityDisabler(this);
        }

        public void IncreaseDashCharge(int amount = 1) => playerData.dashData.dashStruct.IncreaseCharge(amount);
        public void IncreaseDashDuration(float amount = 0.5f) => playerData.dashData.ModifyDuration(amount);
        public void IncreaseDashSpeed(float amount = 1f) => playerData.dashData.ModifySpeed(amount);
    }
}
