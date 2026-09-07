using System.Collections;
using UnityEngine;
using Systems.Gravity;
using Player.Movement.SharedProperties;

namespace Environment.Interactors.Springs
{
    [RequireComponent(typeof(BoxCollider2D))]
    public class Springs : MonoBehaviour, IGravityDisabler
    {
        [SerializeField]
        [Tooltip("The fixed speed the object is launched at. Celeste-style springs set velocity directly rather than applying an impulse, so the launch is identical every time regardless of incoming speed or mass.")]
        private float launchSpeed = 10f;

        [SerializeField]
        Vector2 forceDirection = Vector2.up;

        [SerializeField]
        [Tooltip("How long gravity is suspended after the launch, so the fixed launch speed isn't immediately eaten by gravity. Celeste holds this for a short, fixed window. 0 = gravity acts normally from frame one, same as a jump.")]
        private float gravityFreeDuration = 0.15f;

        private void OnValidate()
        {
            if (launchSpeed <= 0)
            {
                Debug.LogWarning("Launch speed is less than or equal to 0. Please set a positive value for launch speed.");
            }
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (!collision.gameObject.TryGetComponent(out Rigidbody2D rb))
                return;
            if (!collision.gameObject.TryGetComponent(out GravityComponent gravity))
                return;
            if (launchSpeed <= 0)
                return;
            var getObject = collision.gameObject;

            if (getObject.TryGetComponent(out Player.Data.PlayerData playerData) && getObject.TryGetComponent(out CancelMovementEnums cancelMovementEnums))
            {
                cancelMovementEnums.ResetCancelMovement();
                rb.linearVelocity = Vector2.zero;
                //playerData.ResetAllCharges();
            }

            rb.linearVelocity = forceDirection.normalized * launchSpeed;

            if (gravityFreeDuration > 0f)
                StartCoroutine(SuspendGravity(gravity, gravityFreeDuration));
        }

        private IEnumerator SuspendGravity(GravityComponent gravity, float duration)
        {
            gravity.AddGravityDisabler(this);
            yield return new WaitForSeconds(duration);
            gravity.RemoveGravityDisabler(this);
        }
    }
}