using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using DebugN;
using Player.Movement.SharedProperties;
using Player.PowerUps.Blockers;
using Level.Rules;
using Player.Movement.Core;
using ProjectSystems.MathEnums;

//TO DO: Separate Raycasting and collision detection from the blink logic, so that it can be used in other abilities as well.

namespace Player.PowerUps
{
    [RequireComponent(typeof(CapsuleCollider2D))]
    public class Blink : AbstractPlayerAbilities
    {
        CapsuleCollider2D playerCollider;

        InputAction blinkAction;
        InputAction moveAction;
        bool blinkRequested = false;

        Coroutine blinkCoroutine;

        private RaycastHit2D[] blinkHits = new RaycastHit2D[64];
        private ContactFilter2D blinkFilter = ContactFilter2D.noFilter;

        CancelMovementEnums.CancelMovementType blinkDisabler =
            CancelMovementEnums.CancelMovementType.Jump |
            CancelMovementEnums.CancelMovementType.Dash |
            CancelMovementEnums.CancelMovementType.Attack |
            CancelMovementEnums.CancelMovementType.Stun |
            CancelMovementEnums.CancelMovementType.Knockback |
            CancelMovementEnums.CancelMovementType.Blink |
            CancelMovementEnums.CancelMovementType.Cutscene;
        protected override void Awake()
        {
            base.Awake();
            playerCollider = GetComponent<CapsuleCollider2D>();
            blinkAction = inputManager.PlayerInput.Player.Blink;
            moveAction = inputManager.PlayerInput.Player.Movement;
            blinkFilter.useTriggers = true;
        }

        void Update()
        {
            if (blinkAction.triggered)
            {
                blinkRequested = true;
                return;
            }
        }

        private void FixedUpdate()
        {
            if (!CanBlink())
                return;
          
            BlinkVoid(SetBlinkDistance());
            blinkRequested = false;
        }

        bool CanBlink()
        {
            if (!blinkRequested)
                return false;

            var levelData = LevelRulesScript.Instance.MovementStruct().blinkData.blinkStruct;
            if (!playerData.blinkData.blinkStruct.CanUseAbility(levelData.MaxCharges))
            { 
                blinkRequested = false;
                return false; 
            }

            if(cancelMovementEnums.HasAnyFlags(blinkDisabler))
            {
                blinkRequested = false;
                return false;
            }
            return true;
        }

        float SetBlinkDistance()
        {
            var levelData = LevelRulesScript.Instance.MovementStruct().blinkData;
            return Mathf.Min(playerData.blinkData.TotalDistance(), levelData.BlinkDistance);
        }

        void BlinkVoid(float blinkDistance)
        {
            if (DebugMode.DebugModeActive)
                Debug.Log("Blink attempted");

            cancelMovementEnums.AddCancelMovementType(CancelMovementEnums.CancelMovementType.Blink);

            Vector2 moveDirection = GetBlinkDirection(moveAction.ReadValue<Vector2>()).normalized;
            float castDistance = blinkDistance;

            BlinkHitInfo hitInfo = ScanForBlockers(moveDirection, castDistance);
            BlinkCastResult result = ResolveBlinkTravel(hitInfo, castDistance);

            if (result.Cancelled)
            {
                cancelMovementEnums.RemoveCancelMovementType(CancelMovementEnums.CancelMovementType.Blink);
                return;
            }

            ApplyBlink(moveDirection, result.TravelDistance);
            StartBlinkCooldown();
            playerData.blinkData.blinkStruct.ConsumeCharge();
        }

        IEnumerator BlinkCoroutine()
        {
            int ticks = Mathf.RoundToInt(playerData.blinkData.BlinkDuration / Time.fixedDeltaTime);
            for (int i = 0; i < ticks; i++)
                yield return new WaitForFixedUpdate();
            cancelMovementEnums.RemoveCancelMovementType(CancelMovementEnums.CancelMovementType.Blink);
        }
        Vector2 GetBlinkDirection(Vector2 moveInput)
        {
            if (moveInput == Vector2.zero)
                return Vector2.right;
            return moveInput;
        }

        public void IncreaseBlinkCount(int amount = 1) => playerData.blinkData.blinkStruct.IncreaseCharge(amount);
        public void ModifyBlinkDistance(MathEnums.MathOperation modifier, float amount = 1f) => playerData.blinkData.ModifyDistance(amount, modifier);


        private struct BlinkHitInfo
        {
            public bool HardBlock;
            public bool SoftBlock;
            public float Distance;
        }
        private struct BlinkCastResult
        {
            public bool Cancelled;
            public float TravelDistance;
        }

        BlinkHitInfo ScanForBlockers(Vector2 moveDirection, float castDistance)
        {
            Vector2 castSize = new Vector2(playerCollider.bounds.size.x, playerCollider.bounds.size.y * 0.9f);
            BoxCastData boxCastData = new BoxCastData(transform.position, castSize, 0f, moveDirection, blinkFilter, castDistance);
            int hitCount = Cast2D.BoxCast(boxCastData, blinkHits);

            bool foundHard = false;
            bool foundSoft = false;
            float shortestDistance = float.MaxValue;

            for (int i = 0; i < hitCount; i++)
            {
                if (blinkHits[i].collider == playerCollider) continue;
                if (!blinkHits[i].collider.TryGetComponent(out BlinkBlocker blinkBlocker)) continue;

                switch (blinkBlocker.BlockerType)
                {
                    case BlinkBlocker.BlockType.None:
                        continue;

                    case BlinkBlocker.BlockType.TrueBlock:
                        if (blinkHits[i].distance < shortestDistance)
                        {
                            shortestDistance = blinkHits[i].distance;
                            foundHard = true;
                            foundSoft = false;
                        }
                        if (DebugMode.DebugModeActive)
                            Debug.Log("Hard BlinkBlocker hit", blinkHits[i].collider.gameObject);
                        continue;

                    case BlinkBlocker.BlockType.EnvironmentBlock:
                        if (blinkHits[i].distance < shortestDistance)
                        {
                            shortestDistance = blinkHits[i].distance;
                            foundSoft = true;
                        }
                        if (DebugMode.DebugModeActive)
                            Debug.Log("Environment BlinkBlocker hit (stop, don't cancel)", blinkHits[i].collider.gameObject);
                        continue;
                }
            }

            return new BlinkHitInfo { HardBlock = foundHard, SoftBlock = foundSoft, Distance = shortestDistance };
        }

        BlinkCastResult ResolveBlinkTravel(BlinkHitInfo hitInfo, float castDistance)
        {
            if (!hitInfo.SoftBlock && hitInfo.HardBlock)
                return new BlinkCastResult { Cancelled = true };

            if (hitInfo.SoftBlock)
            {
                if (hitInfo.Distance < playerData.blinkData.BlinkDistanceCheck)
                {
                    if (DebugMode.DebugModeActive)
                        Debug.Log("Blink cancelled due to short distance");
                    return new BlinkCastResult { Cancelled = true };
                }
                return new BlinkCastResult { Cancelled = false, TravelDistance = hitInfo.Distance };
            }

            return new BlinkCastResult { Cancelled = false, TravelDistance = castDistance };
        }

        void ApplyBlink(Vector2 moveDirection, float travelDistance)
        {
            playerRb.position = (Vector2)transform.position + moveDirection * travelDistance;
            playerRb.linearVelocity = Vector2.zero;

            if (DebugMode.DebugModeActive)
                Debug.Log("Blinked in direction: " + moveDirection);
        }

        void StartBlinkCooldown()
        {
            if (blinkCoroutine != null)
                StopCoroutine(blinkCoroutine);
            blinkCoroutine = StartCoroutine(BlinkCoroutine());
        }
    }
}