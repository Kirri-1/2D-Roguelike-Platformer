using Level.Rules;
using Player.Movement.SharedProperties;
using UnityEngine;
using UnityEngine.InputSystem;
using Player.Movement.Core;
using ProjectSystems.MathEnums;

namespace Player.Movement.Standard
{    
    public class Movement : AbstractPlayerAbilities
    {
        InputAction moveAction;
        [SerializeField] float deceleration = 50f;

        CancelMovementEnums.CancelMovementType movementDisabler =
            CancelMovementEnums.CancelMovementType.Jump |
            CancelMovementEnums.CancelMovementType.Dash |
            CancelMovementEnums.CancelMovementType.Attack |
            CancelMovementEnums.CancelMovementType.Stun |
            CancelMovementEnums.CancelMovementType.Knockback |
            CancelMovementEnums.CancelMovementType.Blink |
            CancelMovementEnums.CancelMovementType.Cutscene;

        protected override void Awake()
        {
            base.Awake();
            moveAction = inputManager.PlayerInput.Player.Movement;
        }

        private void FixedUpdate()
        {
            if(!CanMove())
                return;
            Move();
        }

        bool CanMove()
        {
            return !cancelMovementEnums.HasAnyFlags(movementDisabler);
        }

        private void Move()
        {
            float playerSpeed = playerData.movementData.TotalSpeed();
            Vector2 moveInput = moveAction.ReadValue<Vector2>();
            float targetX = moveInput.x * playerSpeed;

            if (moveInput.magnitude == 0)
            {
                playerRb.linearVelocity = new Vector2(
                Mathf.MoveTowards(playerRb.linearVelocity.x, 0, deceleration * Time.fixedDeltaTime),
                    playerRb.linearVelocity.y);
                return;
            }

            if (Mathf.Abs(playerRb.linearVelocity.x) > playerSpeed)
            {
                playerRb.linearVelocity = new Vector2(
                    Mathf.MoveTowards(playerRb.linearVelocity.x, targetX, deceleration * Time.fixedDeltaTime),
                    playerRb.linearVelocity.y
                );
            }
            else
            {
                playerRb.linearVelocity = new Vector2(targetX, playerRb.linearVelocity.y);
            }
        }

        public void ModifyMovementSpeed(float amount, MathEnums.MathOperation modifier) => playerData.movementData.ModifyMovementSpeed(amount, modifier);
    }
}
