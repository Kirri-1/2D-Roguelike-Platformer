using UnityEngine;
using System.Collections.Generic;

namespace Systems.Interactors.Platform
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class Platforms : MonoBehaviour
    {

        //TODO: fix MovePlatform so it goes at a decent speed based off of platformSpeed
        //TODO: change movement so it uses Transform and not Rigidbody2D
        [SerializeField]
        private List<Transform> platformPoints = new();
        public List<Transform> PlatformPoints => platformPoints;
        [SerializeField]
        private float platformSpeed = 4f;
        public float PlatformSpeed => platformSpeed;

        [SerializeField]
        private float baseSpeed = 4f;

        private int currentPoint = 0;

        private Rigidbody2D platformRb;

        public bool oneWayTrip = false;

        private bool skipAllChecks = false;
        void Awake()
        {
            platformRb = GetComponent<Rigidbody2D>();
            platformRb.gravityScale = 0f;
        }

        void FixedUpdate()
        {
            MovePlatform();
        }

        public void MovePlatform()
        {
            if (skipAllChecks)
                return;

            var getDistance = Distance.GetDistanceInfo(platformPoints[currentPoint].position, transform.position);

            if(getDistance.distance < 0.1f)
            {
                if(oneWayTrip)
                {
                    if (currentPoint == platformPoints.Count - 1)
                    {
                        skipAllChecks = true;
                        return;
                    }
                }
                currentPoint = (currentPoint + 1) % platformPoints.Count;
                //Debug.Log("")
                platformRb.linearVelocity = Vector2.zero;
                return;
            }

            var goInDirection = getDistance.directionNormalized * platformSpeed;
            Debug.Log($"{goInDirection}");
            platformRb.linearVelocity = goInDirection;
        }

        public void AddPoint(Transform point)
        {
            if(platformPoints.Contains(point))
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
            if (!platformPoints.Contains(point))
                return;

            platformPoints.Remove(point);
        }

        public void ModifySpeed(float speed)
        {
            if (speed < 0)
                return;
            platformSpeed = speed;
        }
        public void ResetSpeed() => platformSpeed = baseSpeed;
    }
}