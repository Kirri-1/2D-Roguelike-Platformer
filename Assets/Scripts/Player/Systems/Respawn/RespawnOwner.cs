using DebugN;
using UnityEngine;

namespace Player.Respawn.Owner
{
    public class RespawnOwner : MonoBehaviour
    {
        [SerializeField]
        Transform respawnerTransform;
        [SerializeField]
        Vector2 _respawnOffset;
        [SerializeField]
        bool canSwitchRespawn = false;
        public bool CanSwitchRespawn => canSwitchRespawn;
        public Transform RespawnerTransform => respawnerTransform;

        public enum AxisPreserveMode
        {
            None,
            PreserveX,
            PreserveY,
            Both
        }

        public enum VelocityPreserveMode
        {
            None,
            PreserveX,
            PreserveY,
            Both
        }

        private void Awake()
        {
            if (respawnerTransform != null)
                transform.position = (Vector2)respawnerTransform.position + _respawnOffset;
        }

        public void SetRespawnPoint(Transform newRespawnerTransform, Vector2 offset = default)
        {
            if (newRespawnerTransform == null)
            {
                if (DebugMode.DebugModeActive)
                    Debug.LogError("Respawner transform cannot be null.");
                return;
            }
            respawnerTransform = newRespawnerTransform;
            _respawnOffset = offset;
        }

        public void Respawn(bool resetVelocity = true)
        {
            if (!HasRespawnPoint())
                return;

            if (TryGetComponent(out Rigidbody2D rb))
            {
                if (resetVelocity)
                    rb.linearVelocity = Vector2.zero;
            }
            transform.position = (Vector2)respawnerTransform.position + _respawnOffset;
        }

        public void PlayerTransition(Vector2 offset = default, VelocityPreserveMode velocityPreserveMode = VelocityPreserveMode.None, AxisPreserveMode axisPreserveMode = AxisPreserveMode.PreserveY)
        {
            if(!HasRespawnPoint())
                return;
            if (TryGetComponent(out Rigidbody2D rb))
                rb.linearVelocity = PreserveVelocity(velocityPreserveMode);

            Vector2 newPosition = (Vector2)respawnerTransform.position + offset;

            newPosition = PreserveAxis(axisPreserveMode, transform.position, newPosition);
            transform.position = newPosition;
        }


        Vector2 PreserveVelocity(VelocityPreserveMode vel)
        {
            if(!TryGetComponent(out Rigidbody2D rb))
                return Vector2.zero;

            switch(vel)
            {
                case VelocityPreserveMode.PreserveX:
                    return new Vector2(rb.linearVelocity.x, 0);
                case VelocityPreserveMode.PreserveY:
                    return new Vector2(0, rb.linearVelocity.y);
                case VelocityPreserveMode.Both:
                    return rb.linearVelocity;
                case VelocityPreserveMode.None:
                    return Vector2.zero;
                default:
                    if (DebugMode.DebugModeActive)
                        Debug.LogError("Invalid VelocityPreserveMode.");
                    return Vector2.zero;
            }
        }

        Vector2 PreserveAxis(AxisPreserveMode axis, Vector2 oldPosition, Vector2 newPosition)
        {
            switch (axis)
            {
                case AxisPreserveMode.PreserveX:
                    newPosition.x = oldPosition.x;
                    break;

                case AxisPreserveMode.PreserveY:
                    newPosition.y = oldPosition.y;
                    break;

                case AxisPreserveMode.Both:
                    newPosition.x = oldPosition.x;
                    newPosition.y = oldPosition.y;
                    break;

                default:
                    if (DebugMode.DebugModeActive)
                        Debug.LogError("Invalid AxisPreserveMode.");
                    break;
            }
            return newPosition;
        }

        public void SetRespawnSwitch(bool canSwitch)
        {
            canSwitchRespawn = canSwitch;
        }

        bool HasRespawnPoint()
        {
            if (respawnerTransform == null)
            {
                if (DebugMode.DebugModeActive)
                    Debug.LogError("Cannot use RespawnOwner without a respawn point.");
                return false;
            }
            return true;
        }
    }
}