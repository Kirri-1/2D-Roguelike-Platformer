using Level.Rules;
using Player.Movement.SharedProperties;
using UnityEngine;
using UnityEngine.InputSystem;
using Player.Movement.Core;
using ProjectSystems.MathEnums;
using Systems.Gravity;

namespace Player.Movement.Standard
{
    public class Movement : AbstractPlayerAbilities
    {
        InputAction moveAction;
        [SerializeField] float deceleration = 50f;
        [SerializeField] GravityComponent gravityComponent;

        CancelMovementEnums.CancelMovementType movementDisabler =
            CancelMovementEnums.CancelMovementType.Jump |
            CancelMovementEnums.CancelMovementType.Dash |
            CancelMovementEnums.CancelMovementType.Blink |
            CancelMovementEnums.CancelMovementType.Cutscene;

        protected override void Awake()
        {
            base.Awake();
            moveAction = inputManager.PlayerInput.Player.Movement;
            if (gravityComponent == null)
                gravityComponent = GetComponent<GravityComponent>();
        }

        private void FixedUpdate()
        {
            if (!CanMove())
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

            Vector2 down = gravityComponent.GravityDirection;
            Vector2 lateralA = new Vector2(-down.y, down.x);
            Vector2 lateral = (Vector2.Dot(lateralA, Vector2.right) >= 0) ? lateralA : -lateralA;

            Vector2 velocity = playerRb.linearVelocity;
            float gravityAxisSpeed = Vector2.Dot(velocity, down);
            float lateralSpeed = Vector2.Dot(velocity, lateral);

            float targetLateral = moveInput.x * playerSpeed;

            if (moveInput.magnitude == 0)
            {
                lateralSpeed = Mathf.MoveTowards(lateralSpeed, 0, deceleration * Time.fixedDeltaTime);
            }
            else if (Mathf.Abs(lateralSpeed) > playerSpeed)
            {
                lateralSpeed = Mathf.MoveTowards(lateralSpeed, targetLateral, deceleration * Time.fixedDeltaTime);
            }
            else
            {
                lateralSpeed = targetLateral;
            }

            playerRb.linearVelocity = (down * gravityAxisSpeed) + (lateral * lateralSpeed) + windComponent.CalculatedWindSpeed;
        }

        public void ModifyMovementSpeed(float amount, MathEnums.MathOperation modifier) => playerData.movementData.ModifyMovementSpeed(amount, modifier);
    }
}