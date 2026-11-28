using DebugHelper.DebugListManagerN;
using Player.PowerUps.Blockers;
using Player.Tags;
using UnityEngine;

namespace Environment.Platforms.OneWay
{
    [RequireComponent(typeof(Collider2D))]
    [RequireComponent(typeof(BlinkBlocker))]
    public class OneWayPlatforms : MonoBehaviour //We now have 1 sided platforms that only allow going up/down/left/right in one way and checks the other side to prevent going back through!
                                                 //may be useful for moving platforms and such (jump under a moving platform and ride it when on top?)
                                                 //Can also use it for a "you went down, you cannot go back", or "you went through the wall, you cannot go back".
    {
        Collider2D objectCollider;
        [SerializeField]
        private Color noHitColor = Color.red;
        [SerializeField]
        private Color hitColor = Color.green;
        [SerializeField]
        private Vector2 boxCastSize;
        [SerializeField]
        private float distance;
        RaycastHit2D[] rayCast = new RaycastHit2D[4];
        [SerializeField]
        private Vector2 rayOffset = Vector2.zero;

        public enum SolidDirection
        {
            LEFT,
            RIGHT,
            UP,
            DOWN
        }
        [SerializeField]
        private SolidDirection direction = SolidDirection.UP;
        private void Awake()
        {
            objectCollider = GetComponent<Collider2D>();
            objectCollider.isTrigger = false;
        }
        private void FixedUpdate()
        {
            DetectPlayer();
        }

        void DetectPlayer()
        {
            Vector2 getDirection = GetDirection();
            Vector2 position = (Vector2)transform.position + rayOffset;
            int hitCount = Cast2D.BoxCast(new BoxCastData
            {
                angle = 0f,
                size = boxCastSize,
                contactFilter = ContactFilter2D.noFilter,
                direction = getDirection,
                origin = position,
                distance = distance,
            }, rayCast);

            bool foundPlayer = false;
            for (int i = 0; i < hitCount; i++)
            {
                var hit = rayCast[i];

                if (!hit.collider.gameObject.TryGetComponent(out PlayerTag playerTag))
                {
                    if (hit.collider.gameObject == null || hit.collider.gameObject == gameObject)
                        continue;
                    DebugListManager.Instance.SendDebugMessage(new DebugMessageStruct
                    {
                        message = $"Didn't find a player. Hit object: {hit.collider.gameObject.name}",
                        category = DebugListManager.DebugCategory.Info,
                        channelName = "OneWayPlatform",
                        sourceComponent = this,
                        gameObject = hit.collider.gameObject
                    });
                    continue;
                }
                DebugListManager.Instance.SendDebugMessage(new DebugMessageStruct
                {
                    message = $"Found player. Hit object: {hit.collider.gameObject.name}",
                    category = DebugListManager.DebugCategory.Info,
                    channelName = "OneWayPlatform",
                    sourceComponent = this,
                    gameObject = hit.collider.gameObject
                });
                foundPlayer = true;
            }

            Color foundPlayerColor;
            if (foundPlayer)
            {
                objectCollider.isTrigger = false;
                foundPlayerColor = hitColor;
            }
            else
            {
                objectCollider.isTrigger = true;
                foundPlayerColor = noHitColor;
            }
            DebugListManager.Instance.SendDebugMessage(new DebugMessageStruct
            {
                message = $"Found Player: {foundPlayer}. ",
                category = DebugListManager.DebugCategory.Info,
                channelName = "OneWayPlatform",
                sourceComponent = this,
                gameObject = null
            });


            Debug.DrawRay(position, getDirection * distance, foundPlayerColor);
        }

        private Vector2 GetDirection()
        {
            switch (direction)
            {
                case SolidDirection.LEFT:
                    return Vector2.left;

                case SolidDirection.RIGHT:
                    return Vector2.right;

                case SolidDirection.UP:
                    return Vector2.up;

                case SolidDirection.DOWN:
                    return Vector2.down;

                default:
                    return Vector2.up;
            }
        }
    }
}
