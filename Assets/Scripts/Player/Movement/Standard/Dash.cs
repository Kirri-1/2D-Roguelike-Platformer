using Level.Rules;
using Player.Movement.SharedProperties;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using Player.Movement.Core;
using Systems.Gravity;
using ProjectSystems.MathEnums;
using DebugHelper.DebugListManagerN;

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
            if (dashDirection == Vector2.zero)
                dashDirection = Vector2.right;

            dashDirection = dashDirection.normalized;

            float elapsed = 0f;
            while (elapsed < dashDuration)
            {
                if ((cancelMovementEnums.cancelMovementType & CancelMovementEnums.CancelMovementType.Dash) == 0)
                {
                    DebugListManager.Instance.SendDebugMessage(new DebugMessageStruct
                    {
                        message = "Dash Cancelled",
                        category = DebugListManager.DebugCategory.Info,
                        sourceComponent = this,
                        channelName = "Dash",
                        gameObject = null
                    });
                    Debug.Log("Dash cancelled");
                    gravity.RemoveGravityDisabler(this);
                    yield break;
                }
                playerRb.linearVelocity = (dashDirection * dashSpeed);
                elapsed += Time.fixedDeltaTime;
                yield return new WaitForFixedUpdate();
            }

            Vector2 gravityDown = gravity.GravityDirection;
            if (Vector2.Dot(dashDirection, gravityDown) > 0)
                playerRb.linearVelocity = new Vector2(playerRb.linearVelocity.x, 0);

            cancelMovementEnums.RemoveCancelMovementType(CancelMovementEnums.CancelMovementType.Dash);
            gravity.RemoveGravityDisabler(this);
        }

        public void IncreaseMaxDashCharge(int amount = 1) => playerData.dashData.dashStruct.IncreaseMaxCharge(amount);
        public void IncreaseDashDuration(float amount = 0.5f) => playerData.dashData.ModifyDuration(amount, MathEnums.MathOperation.Add);
        public void IncreaseDashSpeed(float amount = 1f) => playerData.dashData.ModifySpeed(amount, MathEnums.MathOperation.Add);
    }
}
