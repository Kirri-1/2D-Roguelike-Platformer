using DebugHelper.DebugListManagerN;
using UnityEngine;
namespace Player.HurtBox
{
    [RequireComponent(typeof(BoxCollider2D))]
    public class HurtBoxComponent : MonoBehaviour
    {
        private BoxCollider2D hurtBoxCollider;
        public BoxCollider2D HurtBoxCollider => hurtBoxCollider;
        private Vector2 defaultHurtBoxSize;
        private Vector2 defaultHurtBoxOffset;
        public Vector2 DefaultHurtBoxSize => defaultHurtBoxSize;

        private void Awake()
        {
            hurtBoxCollider = GetComponent<BoxCollider2D>();
            if (!hurtBoxCollider)
            {
                DebugListManager.Instance.SendDebugMessage(new DebugMessageStruct
                {
                    message = "BoxCollider2D not found on HurtBoxComponent.",
                    channelName = "Player",
                    category = DebugListManager.DebugCategory.Assert,
                    sourceComponent = this
                });
                return;
            }
            defaultHurtBoxSize = hurtBoxCollider.size;
            defaultHurtBoxOffset = hurtBoxCollider.offset;
        }
        public void SetHurtBoxSize(Vector2 newSize, Vector2 newOffset)
        {
            if (!hurtBoxCollider)
                return;
            newSize = new Vector2(Mathf.Max(newSize.x, 0.1f), Mathf.Max(newSize.y, 0.1f)); // Ensure the size is not negative or zero
            hurtBoxCollider.size = newSize;
            hurtBoxCollider.offset = newOffset;
        }
        public void ResetHurtBoxSize()
        {
            if (!hurtBoxCollider)
                return;
            hurtBoxCollider.size = defaultHurtBoxSize;
            hurtBoxCollider.offset = defaultHurtBoxOffset;
        }
    }
}