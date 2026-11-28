using DebugN;
using UnityEngine;
using Environment.Data;
using System.Collections.Generic;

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
            TryGetEnvironmentData(out var environmentdata) &&
            environmentdata.RechargeType == EnvironmentData.EnvironmentRechargeType.Recharge;

        public bool isDrainingCharge =>
            TryGetEnvironmentData(out var environmentdata) &&
            environmentdata.RechargeType == EnvironmentData.EnvironmentRechargeType.Drain;

        public EnvironmentData.EnvironmentCollisionType? CollisionType =>
            TryGetEnvironmentData(out var environmentdata) ? environmentdata.CollisionType : null;

        Dictionary<GameObject, EnvironmentDataDictionary> environments = new(); //attempted to save performance by caching anything with EnvironmentData, using GameObject as the key, only because
                                                                                        //no game object with this should ever be destroyed to begin with, maybe only disabled/enabled

        private void FixedUpdate()
        {
            var filter = new ContactFilter2D
            {
                useTriggers = true
            };

            Collider2D[] results = new Collider2D[4];

            int count = Physics2D.OverlapCircle(
                groundCheck.position,
                checkRadius,
                filter,
                results
            );
            groundHit = null;
            for(int i = 0; i < count; i++)
            {
                var result = results[i];
                if (result == null)
                    continue;

                if (!environments.ContainsKey(result.gameObject))
                {
                    if (!result.TryGetComponent(out EnvironmentData environmentdata))
                        continue;

                    groundHit = result;
                    environments.Add(result.gameObject, new EnvironmentDataDictionary(result.gameObject, environmentdata));
                    break;
                }
                else
                {
                    groundHit = result;
                }
            }
        }

        private bool TryGetEnvironmentData(out EnvironmentData environmentdata)
        {
            environmentdata = null;
            if (groundHit == null)
                return false;
            return groundHit.TryGetComponent(out environmentdata);
        }

        public (EnvironmentData environmentdata, EnvironmentData.EnvironmentRechargeType? rechargeType, EnvironmentData.RechargeableAbilitiesEnum? rechargeableAbilities) TryGetEnvironmentAndType()
        {
            if (!TryGetEnvironmentData(out EnvironmentData environmentdata))
                return (null, null, null);

            return (environmentdata, environmentdata.RechargeType, environmentdata.RechargeableAbilities);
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
            if (hit.TryGetComponent(out EnvironmentData environmentdata))
            {
                return environmentdata.RechargeType switch
                {
                    EnvironmentData.EnvironmentRechargeType.Recharge => Color.blue,
                    EnvironmentData.EnvironmentRechargeType.Drain => Color.yellow,
                    _ => Color.green
                };
            }
            return Color.green;
        }
    }

    public class EnvironmentDataDictionary
    {
        public GameObject gameObject;
        public EnvironmentData environmentData;

        public EnvironmentDataDictionary(GameObject gameObject, EnvironmentData environmentData)
        {
            this.gameObject = gameObject;
            this.environmentData = environmentData;
        }
    }
}