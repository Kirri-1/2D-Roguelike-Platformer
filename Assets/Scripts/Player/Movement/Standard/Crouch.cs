using DebugHelper.DebugListManagerN;
using Player.HurtBox;
using Player.InputManagerN;
using Player.Movement.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using Player.Movement.SharedProperties;
using System.Collections.Generic;

namespace Project.Player.Movement.Standard
{
    [RequireComponent(typeof(CapsuleCollider2D))]
    public class CrouchComponent : AbstractPlayerAbilities
    {
        HurtBoxComponent hurtBox;
        CapsuleCollider2D physicsCollider;

        InputAction crouchAction;


        [Header("Crouch Settings")]
        [SerializeField]
        [Tooltip("The amount to reduce the height of the hurtbox when crouching")]
        private Vector2 hurtBoxSizeReduction = new Vector2(0.5f, 0.5f); // The amount to reduce the height of the hurtbox when crouching
        [SerializeField]
        [Tooltip("The offset to apply to the hurtbox when crouching, keeping the bottom edge anchored")]
        private Vector2 hurtBoxCrouchOffset;
        [SerializeField]
        [Tooltip("The amount to reduce the height of the physics collider when crouching")]
        private Vector2 physicsColliderSizeReduction = new Vector2(0.5f, 0.5f); // The amount to reduce the height of the physics collider when crouching
        [SerializeField]
        [Tooltip("The offset to apply to the physics collider when crouching, keeping the bottom edge anchored")]
        private Vector2 physicsColliderCrouchOffset;
        private Vector2 defaultPhysicsColliderSize;
        private Vector2 defaultPhysicsColliderOffset;
        bool isCrouching = false;
        private readonly RaycastHit2D[] crouchCheckHits = new RaycastHit2D[8];

        [Header("Crouch Check Settings")]
        [SerializeField]
        [Tooltip("Distance to check above the player for obstacles when trying to stand up")]
        float crouchCheckDistance = 0.7f; // Distance to check above the player for obstacles

        [Header("Crouch Toggler")]
        [SerializeField]
        [Tooltip("Handles whether crouching is toggled or not")]
        private bool crouchToggle = false;

        HashSet<CancelMovementEnums.CancelMovementType> crouchDisabler = new HashSet<CancelMovementEnums.CancelMovementType>
        {
            CancelMovementEnums.CancelMovementType.Cutscene
        };
        protected override void Awake()
        {
            base.Awake();
            physicsCollider = GetComponent<CapsuleCollider2D>();
            if (!physicsCollider)
            {
                DebugListManager.Instance.SendDebugMessage(new DebugMessageStruct
                {
                    message = "CapsuleCollider2D not found in Crouch component.",
                    channelName = "Player",
                    category = DebugListManager.DebugCategory.Assert,
                    sourceComponent = this
                });
                return;
            }
            hurtBox = GetComponentInChildren<HurtBoxComponent>();
            if (!hurtBox)
            {
                DebugListManager.Instance.SendDebugMessage(new DebugMessageStruct
                {
                    message = "HurtBoxComponent not found in children of Crouch component.",
                    channelName = "Player",
                    category = DebugListManager.DebugCategory.Assert,
                    sourceComponent = this
                });
                return;
            }
            defaultPhysicsColliderSize = physicsCollider.size;
            defaultPhysicsColliderOffset = physicsCollider.offset;
            crouchAction = inputManager.PlayerInput.Player.Crouch;
        }
        private void OnEnable()
        {
            crouchAction.Enable();
        }
        private void OnDisable()
        {
            crouchAction.Disable();
        }
        private void Update()
        {
            if (cancelMovementEnums.HasAnyFlagHashSet(crouchDisabler))
            {
                if(physicsCollider.size != defaultPhysicsColliderSize || isCrouching)
                    ResetCrouch();
                return;
            }
            if(!crouchToggle)
                isCrouching = crouchAction.IsPressed();
            else if (crouchAction.WasPressedThisFrame())
                    isCrouching = !isCrouching;

            if (isCrouching)
                HandleCrouch();
            else if (groundCheck.isGrounded && IsObjectAbovePlayer()) //makes sure the player doesn't stand up into a ceiling or other object, but doesn't force crouching if the player is in the air and the crouch button is released
                HandleCrouch();
            else
                ResetCrouch();
        }

        void HandleCrouch()
        {
            if (!hurtBox || !physicsCollider)
                return;
            if(physicsCollider.size == physicsColliderSizeReduction)
                return;

            hurtBox.SetHurtBoxSize(hurtBoxSizeReduction, hurtBoxCrouchOffset);
            physicsCollider.size = physicsColliderSizeReduction;
            physicsCollider.offset = physicsColliderCrouchOffset;
        }
        void ResetCrouch()
        {
            if (!hurtBox || !physicsCollider)
                return;
            if (physicsCollider.size == defaultPhysicsColliderSize)
                return;
            hurtBox.ResetHurtBoxSize();
            physicsCollider.size = defaultPhysicsColliderSize;
            physicsCollider.offset = defaultPhysicsColliderOffset;
            isCrouching = false;
        }

        bool IsObjectAbovePlayer()
        {
            Vector2 up = -gravity.GravityDirection;
            int hitCount = Physics2D.Raycast(transform.position, up, ContactFilter2D.noFilter, crouchCheckHits, crouchCheckDistance);
            Debug.DrawLine(transform.position, transform.position + (Vector3)(up * crouchCheckDistance), Color.magenta);
            for (int i = 0; i < hitCount; i++)
            {
                var hit = crouchCheckHits[i];
                if (hit.collider == null || hit.collider == physicsCollider || hit.collider == hurtBox.HurtBoxCollider)
                    continue;
                return true;
            }
            return false;
        }
    }
}