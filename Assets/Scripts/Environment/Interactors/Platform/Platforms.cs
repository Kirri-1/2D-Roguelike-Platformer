using Alchemy.Serialization;
using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

namespace Systems.Interactors.Platform
{
    [AlchemySerialize]
    public partial class Platforms : MonoBehaviour //Platforms can now work in any direction, and be combined with "One Way Platforms" effectively!
    {
        [AlchemySerializeField, NonSerialized]
        private HashSet<Transform> alchemyTest = new(); //this is to show how to use Alchemy to serialize things


        [SerializeField] private List<Transform> platformPoints = new();
        public List<Transform> PlatformPoints => platformPoints;

        [SerializeField] private float platformSpeed = 4f;
        public float PlatformSpeed => platformSpeed;

        [SerializeField] private float baseSpeed = 4f;

        [SerializeField] private float rideDetectionDistance = 0.1f;
        [SerializeField]
        private float raySizeY;


        private int currentPoint = 0;
        public bool oneWayTrip = false;
        public bool moveObjects = true;

        private BoxCollider2D platformCollider;
        private Vector2 currentVelocity;

        private readonly HashSet<Rigidbody2D> currentRiders = new();
        private readonly HashSet<Rigidbody2D> previousRiders = new();


        private readonly RaycastHit2D[] hitBuffer = new RaycastHit2D[16];

        private enum RayDirection
        {
            Up,
            Left,
            Right,
            Down
        }
        [SerializeField]
        private RayDirection rayDirection = RayDirection.Up;

        void Awake()
        {
            platformCollider = GetComponent<BoxCollider2D>();
        }

        void FixedUpdate()
        {
            MovePlatform();
            DetectRiders();
            CarryRiders();
            HandleDepartures();
        }

        public void MovePlatform()
        {
            if (platformPoints.Count == 0)
                return;

            Vector2 beforeMove = transform.position;

            var getDistance = Distance.GetDistanceInfo(platformPoints[currentPoint].position, transform.position);
            if (getDistance.distance < 0.1f)
            {
                if (oneWayTrip)
                    this.enabled = false;

                currentPoint = (currentPoint + 1) % platformPoints.Count;
                currentVelocity = Vector2.zero;
                return;
            }

            transform.position = Vector2.MoveTowards(
                transform.position,
                platformPoints[currentPoint].position,
                platformSpeed * Time.fixedDeltaTime
            );

            currentVelocity = ((Vector2)transform.position - beforeMove) / Time.fixedDeltaTime;
        }

        private void DetectRiders()
        {
            previousRiders.Clear();
            foreach (var rb in currentRiders)
                previousRiders.Add(rb);

            currentRiders.Clear();

            if (!moveObjects || platformCollider == null)
                return;

            Bounds bounds = platformCollider.bounds;
            Vector2 origin = bounds.center;
            origin.y = bounds.max.y;
            Vector2 size = new Vector2(bounds.size.x, raySizeY);
            Vector2 direction = GetRayDirection();

            int hitCount = Cast2D.BoxCast(new BoxCastData
            {
                angle = 0f,
                size = size,
                contactFilter = ContactFilter2D.noFilter,
                direction = direction,
                origin = origin,
                distance = rideDetectionDistance,
            }, hitBuffer);

            Debug.DrawRay(origin, direction, Color.red);

            for (int i = 0; i < hitCount; i++)
            {
                var hit = hitBuffer[i];
                if (hit.rigidbody == null) continue;
                if (hit.rigidbody.bodyType != RigidbodyType2D.Dynamic) continue;

                if (!hit.collider.TryGetComponent<Rideable>(out _)) continue;

                currentRiders.Add(hit.rigidbody);
            }
        }


        Vector2 GetRayDirection()
        {
            switch (rayDirection)
            {
                case RayDirection.Up:
                    return Vector2.up;

                case RayDirection.Down:
                    return Vector2.down;

                case RayDirection.Left:
                    return Vector2.left;

                case RayDirection.Right:
                    return Vector2.right;

                default:
                    return Vector2.up;
            }
        }
        private void CarryRiders()
        {
            if (currentRiders.Count == 0)
                return;

            Vector2 delta = currentVelocity * Time.fixedDeltaTime;
            foreach (var rb in currentRiders)
            {
                if (rb == null) continue;
                rb.position += currentVelocity * Time.fixedDeltaTime;
                //rb.MovePosition(rb.position + delta);
            }
        }

        private void HandleDepartures()
        {
            foreach (var rb in previousRiders)
            {
                if (rb == null) continue;
                if (!currentRiders.Contains(rb))
                {
                    rb.linearVelocity += currentVelocity;
                }
            }
        }

        public void AddPoint(Transform point)
        {
            if (platformPoints.Contains(point))
            {
#if UNITY_EDITOR
                Debug.LogWarning($"{gameObject.name} already contains {point.gameObject}'s transform in the list!");
#endif
                return;
            }
            platformPoints.Add(point);
        }

        public void RemovePoint(Transform point)
        {
            platformPoints.Remove(point);
        }

        public void ModifySpeed(float speed)
        {
            if (speed < 0) return;
            platformSpeed = speed;
        }

        public void ResetSpeed() => platformSpeed = baseSpeed;
    }
}