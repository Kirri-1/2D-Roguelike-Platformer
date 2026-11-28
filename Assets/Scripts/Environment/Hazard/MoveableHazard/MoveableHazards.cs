using DebugHelper.DebugListManagerN;
using Environment.Hazards;
using Player.Respawn.Owner;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Hazard.Moveable
{
    [RequireComponent(typeof(Collider2D))]
    public class MoveableHazards : RespawnCheck
    {
        Collider2D entityCollider;

        [SerializeField]
        private float waitDuration = 2.0f;

        private bool canMove = true;

        private int currentPoint = 0;

        [SerializeField]
        private float entitySpeed = 3.0f;

        private Vector2 currentVelocity;        

        [SerializeField]
        private List<Transform> movePoints = new();

        Coroutine entityMove;
        protected override void Awake()
        {
            base.Awake();
            entityCollider = GetComponent<Collider2D>();
            if (movePoints.Count == 0)
            {
                DebugListManager.Instance.SendDebugMessage(new DebugMessageStruct
                {
                    message = $"There's no movepoints for entity: {gameObject.name}!",
                    category = DebugListManager.DebugCategory.Error,
                    channelName = "MoveableEntities",
                    sourceComponent = this
                });
                return;
            }
            transform.position = movePoints[0].position;
            entityCollider.isTrigger = true;
        }

        private void Start()
        {
            entityMove = StartCoroutine(EntityMoveCoroutine());
        }

        protected override void OnTriggerEnter2D(Collider2D collision)
        {
            base.OnTriggerEnter2D(collision);

            if (!hitHurtBox)
                return;
            ResetEntity(); //eventually this will actually be delegated to a "ResetLevel" instead of here
        }

        protected override void OnTriggerExit2D(Collider2D collision)
        {
            base.OnTriggerExit2D(collision);
        }

        bool IsAtPoint()
        {
            Vector2 hazardPosition = (Vector2)transform.position;
            for (int i = 0; i <  movePoints.Count; i++)
            {
                if (!IsObjectClose(0.1f, i, false))
                    continue;
                return true;
            }
            return false;
        }

        bool IsObjectClose(float distance, int getPoint, bool equalTo = false)
        {
            Vector2 hazardPosition = (Vector2)transform.position;
            Vector2 pointPosition = (Vector2)movePoints[getPoint].position;
            var getDistance = Distance.GetDistanceInfo(pointPosition, hazardPosition);

            if (equalTo)
            {
                if (getDistance.distance <= 0.1f)
                    return true;
                else
                    return false;
            }
            else
            {
                if (getDistance.distance < 0.1f)
                    return true;
                return false;
            }
        }

        public void StartCoroutine()
        {
            if (entityMove != null)
            {
                StopCoroutine(entityMove);
            }
            entityMove = StartCoroutine(EntityMoveCoroutine());
        }

        public void DisableObject()
        {
            if(entityMove != null)
            {
                StopCoroutine(entityMove);
                entityMove = null;
            }    
             gameObject.SetActive(false);
        }

        IEnumerator EntityMoveCoroutine()
        {
            if (movePoints.Count == 0)
                yield return null;

            while(true)
            {
                if (!canMove)
                {
                    yield return null;
                    continue;
                } //allows for disabling movement when something happens. probably something like "cutscene", "death", or anything that requires certain things to freeze for a short period without freezing time itself

                bool isObjectClose = IsObjectClose(0.1f, currentPoint, false);

                if (isObjectClose)
                    yield return new WaitForSeconds(waitDuration); //wait this many seconds before going from one point to another, if already at a point
                yield return new WaitForFixedUpdate(); //so everything is on physics instead of regular update

                Vector2 beforeMove = transform.position;

                if (isObjectClose)
                {
                    currentPoint = (currentPoint + 1) % movePoints.Count;
                    currentVelocity = Vector2.zero;
                    yield return null;
                }

                transform.position = Vector2.MoveTowards(
                    transform.position,
                    movePoints[currentPoint].position,
                    entitySpeed * Time.fixedDeltaTime
                );

                currentVelocity = ((Vector2)transform.position - beforeMove) / Time.fixedDeltaTime;
            }
        }

        public void SetCanMove(bool entityCanMove = true) => canMove = entityCanMove;

        public void ResetEntity()
        {
            transform.position = movePoints[0].position;
            currentPoint = 0;
            currentVelocity = Vector2.zero;
        }
    }
}
