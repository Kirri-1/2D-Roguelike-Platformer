using System.Collections.Generic;
using Systems.Gravity;
using UnityEngine;

namespace Systems.Interactors.Conveyor
{
    public class Conveyors : MonoBehaviour, IGravityDisabler
    {
        [SerializeField]
        private float conveyorSpeed = 5.0f;
        [SerializeField]
        private Vector2 conveyorDirection = Vector2.zero;

        private readonly HashSet<Rigidbody2D> activeRigidbodies = new();
        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.gameObject.TryGetComponent<GravityComponent>(out GravityComponent gravityComponent))
            {
                gravityComponent.AddGravityDisabler(this);
            }
            if (collision.rigidbody == null)
                return;
            if (collision.rigidbody != null)
            {
                activeRigidbodies.Add(collision.rigidbody);
            }
        }
        private void OnCollisionExit2D(Collision2D collision)
        {
            if (collision.gameObject.TryGetComponent<GravityComponent>(out GravityComponent gravityComponent))
            {
                gravityComponent.RemoveGravityDisabler(this);
            }
            if (collision.rigidbody == null)
                return;
            activeRigidbodies.Remove(collision.rigidbody);
        }

        void HandleConveyor(Rigidbody2D objectRb)
        {
            Vector2 normalizedDirection = conveyorDirection.normalized;

            float currentSpeedOnBelt = Vector2.Dot(objectRb.linearVelocity, normalizedDirection);

            float speedDifference = conveyorSpeed - currentSpeedOnBelt;

            if (speedDifference > 0)
            {
                Vector2 velocityImpulse = normalizedDirection * speedDifference;

                objectRb.linearVelocity += velocityImpulse;
            }
        }

        private void FixedUpdate()
        {
            activeRigidbodies.RemoveWhere(rb => rb == null || !rb.gameObject.activeInHierarchy);
            foreach (var objectRb in activeRigidbodies)
            {
                HandleConveyor(objectRb);
            }
        }
    }
}