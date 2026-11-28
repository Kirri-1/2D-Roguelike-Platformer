using Systems.Gravity;
using UnityEngine;

namespace Environment.GravityZone
{
    [RequireComponent(typeof(Collider2D))]
    public class GravityZones : MonoBehaviour
    {
        Collider2D gravityCollider;
        [Header("Gravity Zone Settings")]
        [SerializeField]
        private Vector2 vectorDirection;
        public Vector2 VectorDirection => vectorDirection;
        private void Awake()
        {
            gravityCollider = GetComponent<Collider2D>();
            gravityCollider.isTrigger = true;
            if (vectorDirection == Vector2.zero)
                vectorDirection = Vector2.down;
            vectorDirection = vectorDirection.normalized;
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (!collision.TryGetComponent(out GravityComponent gravityComponent))
                return;

            gravityComponent.PushGravityZone(this);
        }
        private void OnTriggerExit2D(Collider2D collision)
        {
            if (!collision.TryGetComponent(out GravityComponent gravityComponent))
                return;

            gravityComponent.PopGravityZone(this);
        }
#if UNITY_EDITOR
        private void OnValidate()
        {
            if(vectorDirection == Vector2.zero)
            {
                Debug.LogError($"<color=magenta>GravityZones</color>. <color=#FF6666>Message: VectorDirection is equal to {Vector2.zero}! Please fix this before runtime!</color>");
            }
        }
#endif
    }
}
