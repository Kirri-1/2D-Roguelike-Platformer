using DebugN;
using UnityEngine;
using Environment.Floors;

namespace Player.Checks
{
    public class GroundCheck : MonoBehaviour
    {
        public Transform groundCheck;
        public LayerMask groundMask;

        [SerializeField]
        float checkRadius = 0.3f;

        private Collider2D groundHit;

        public bool isGrounded => groundHit != null;

        public bool isRechargable =>
            TryGetFloor(out var floor) &&
            floor.RechargeType == Floor.FloorRechargeType.Recharge;

        public bool isDrainingCharge =>
            TryGetFloor(out var floor) &&
            floor.RechargeType == Floor.FloorRechargeType.Drain;

        public Floor.FloorCollisionType? CollisionType =>
            TryGetFloor(out var floor) ? floor.CollisionType : null;

        private void FixedUpdate() //will be called before movement abilities, via Script Execution Order
        {
            groundHit = Physics2D.OverlapCircle(groundCheck.position, checkRadius, groundMask);
        }

        private bool TryGetFloor(out Floor floor)
        {
            floor = null;
            if (groundHit == null)
                return false;
            return groundHit.TryGetComponent(out floor);
        }

        public (Floor floor, Floor.FloorRechargeType? rechargeType, Floor.RechargeableAbilitiesEnum? rechargeableAbilities) TryGetFloorAndType()
        {
            if (!TryGetFloor(out Floor floor))
                return (null, null, null);

            return (floor, floor.RechargeType, floor.RechargeableAbilities);
        }

        private void OnDrawGizmos()
        {
            if (!DebugMode.DebugModeActive)
                return;

            Gizmos.color = isGrounded ? GizmoColorFor(groundHit) : Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, checkRadius);
        }

        private Color GizmoColorFor(Collider2D hit)
        {
            if (hit.TryGetComponent(out Floor floor))
            {
                return floor.RechargeType switch
                {
                    Floor.FloorRechargeType.Recharge => Color.blue,
                    Floor.FloorRechargeType.Drain => Color.yellow,
                    _ => Color.green
                };
            }
            return Color.green;
        }
    }
}