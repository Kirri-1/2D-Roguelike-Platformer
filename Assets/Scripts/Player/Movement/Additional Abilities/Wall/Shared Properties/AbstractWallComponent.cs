using Player.Data;
using Player.InputManagerN;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using Systems.Gravity;
using Environment.EnvironmentalObjects;
namespace Player.Movement.AdditionalAbilities.WallAbilities
{
    [RequireComponent(typeof(PlayerData))]
    [RequireComponent(typeof(WallStateComponent))]
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(GravityComponent))]
    public abstract class AbstractWallComponent : MonoBehaviour
    {
        protected PlayerData playerData;
        protected Wall currentWall;
        protected WallStateComponent wallState;
        protected Rigidbody2D playerRb;
        protected InputAction abilityAction;
        protected InputManager inputManager;
        protected GravityComponent gravity;

        [SerializeField]
        protected Collider2D physicsBox;
        [SerializeField]
        protected Collider2D hurtBox;

        [SerializeField]
        protected float wallCheckDistance = 0.7f;

        protected Vector2 wallNormal;

        protected virtual void Awake()
        {
            abilityAction = InputManager.Instance.PlayerInput.Player.Movement;
            playerData = GetComponent<PlayerData>();
            wallState = GetComponent<WallStateComponent>();
            playerRb = GetComponent<Rigidbody2D>();
            gravity = GetComponent<GravityComponent>();
            inputManager = InputManager.Instance;
        }

        protected virtual void Update()
        {
            //ResetWallStamina();
            currentWall = CheckForWall();
        }

        Wall CheckForWall()
        {
            Wall wall = CheckDirection(Vector2.right);
            if (wall != null)
            {
                wallNormal = Vector2.left;
                return wall;
            }

            wall = CheckDirection(Vector2.left);
            if (wall != null)
            {
                wallNormal = Vector2.right;
                return wall;
            }

            return null;
        }

        Wall CheckDirection(Vector2 direction)
        {
            RaycastHit2D[] hits = Physics2D.RaycastAll(transform.position, direction, wallCheckDistance);
            Wall result = null;
            foreach (var hit in hits)
            {
                if (hit.collider == null)
                    continue;
                if (hit.collider == physicsBox || hit.collider == hurtBox)
                    continue;
                if (hit.collider.TryGetComponent(out Wall wall))
                {
                    result = wall;
                    break;
                }
            }
            Color rayColor = result == null ? Color.red : Color.green;
            Debug.DrawRay(transform.position, direction * wallCheckDistance, rayColor);
            return result;
        }

        protected bool IsCorrectWallState(params WallStateComponent.WallStateType[] wallStateTypes)
        {
            return wallStateTypes.Contains(wallState.WallState);
        }

        protected virtual void ResetWallStamina()
        {
            playerData.staminaData.staminaStruct.ResetCharges();
        }
    }
}