using Environment.GravityZone;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Systems.Gravity
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class GravityComponent : MonoBehaviour
    {
        #region Inspector Settings
        [Header("Jump Math Settings")]
        [SerializeField]
        [Tooltip("How many units high the jump should reach. Automatically calculates base gravity strength.")]
        private float targetJumpHeight = 4.0f;
        public float TargetJumpHeight => targetJumpHeight;

        [SerializeField]
        [Tooltip("How many seconds it takes to reach the peak of the jump. Automatically calculates base gravity strength.")]
        private float timeToJumpApex = 0.4f;
        public float TimeToJumpApex => timeToJumpApex;

        [Header("Gravity Settings")]
        [SerializeField]
        [Tooltip("The calculated strength of the gravity force applied to the object. Backed by jump kinematics.")]
        private float gravityStrength;
        public float GravityStrength => gravityStrength;

        [SerializeField]
        [Tooltip("The multiplier applied to the object while rising normally in the air.")]
        private float riseMultiplier = 1.0f;

        [SerializeField]
        [Tooltip("The multiplier applied to the gravity force when the object is falling.")]
        private float fallMultiplier = 3.5f;

        [SerializeField]
        [Tooltip("The maximum downward (gravity-axis) terminal speed the object can reach. Only clamps the gravity-axis component of velocity, not the whole vector.")]
        private float terminalVelocity = 20f;

        [SerializeField]
        [Tooltip("Maximum upward jump/boost speed.")]
        private float upwardTerminalVelocity = 50f;

        [SerializeField]
        [Tooltip("Whether gravity should be applied to the object.")]
        private bool doGravity = true;
        public bool DoGravity => doGravity;

        [SerializeField]
        [Tooltip("Whether the jump is being cut short (e.g., when the player releases the jump button).")]
        private bool jumpCut = false;
        public bool JumpCut => jumpCut;

        [SerializeField]
        [Tooltip("The multiplier applied to the gravity force when the jump is cut short.")]
        private float jumpCutMultiplier = 3f;

        [Header("Apex Tuning")]
        [SerializeField]
        [Tooltip("Reduces gravity near the apex of the jump to give a tiny window of weightlessness.")]
        private float apexHangMultiplier = 0.5f;

        [SerializeField]
        [Tooltip("The threshold velocity magnitude along the gravity axis to trigger the apex hang behavior.")]
        private float apexThreshold = 1.0f;

        [Header("Directional Settings")]
        [SerializeField]
        [Tooltip("The normalized direction \"down\" currently points. Redirect this to make gravity pull toward a wall or ceiling.")]
        private Vector2 gravityDirection = Vector2.down;
        public Vector2 GravityDirection => gravityDirection;

        [SerializeField]
        [Tooltip("How fast gravityDirection rotates toward a newly-set target direction, in degrees/sec. 0 = snap instantly.")]
        private float redirectTurnSpeed = 0f;

        [SerializeField]
        private bool isHovering = false;
        public bool IsHovering => isHovering;

        [SerializeField]
        [Tooltip("The multiplier applied to gravity while stalling (should be less than fallMultiplier ")]
        private float hoverMultiplier = 0.5f;
        public float HoverMultiplier => hoverMultiplier;


        private Vector2 targetGravityDirection = Vector2.down;

        private Rigidbody2D objectRb;
        private readonly HashSet<IGravityDisabler> gravityDisablers = new HashSet<IGravityDisabler>();
        public bool IsGravityDisabled => gravityDisablers.Count > 0;

        [SerializeField]
        private bool hasCheckedInvalidSettings = false;
        #endregion

        private readonly List<GravityZones> activeZones = new();

        private void Awake()
        {
            objectRb = GetComponent<Rigidbody2D>();
            objectRb.gravityScale = 0f;
            hasCheckedInvalidSettings = false;
            targetGravityDirection = gravityDirection;
            CalculateKinematics();
        }

        private void FixedUpdate()
        {
            TickRedirect();
            HandleGravity();
        }

        public void CalculateKinematics()
        {
            if (timeToJumpApex <= 0) return;
            gravityStrength = (2f * targetJumpHeight) / (timeToJumpApex * timeToJumpApex);
        }

        #region Validation
        private void ErrorMessage(string parameterName)
        {
#if UNITY_EDITOR
            string cannotBeNegative = " <color=red>cannot be negative!</color>";
            if (hasCheckedInvalidSettings)
                return;
            Debug.Log($"<color=purple>{parameterName}</color> {cannotBeNegative}");
#endif
        }
        #endregion

        #region Gravity Disabler API
        public void AddGravityDisabler(IGravityDisabler disabler) => gravityDisablers.Add(disabler);
        public void RemoveGravityDisabler(IGravityDisabler disabler) => gravityDisablers.Remove(disabler);
        #endregion

        private void TickRedirect()
        {
            if (gravityDirection == targetGravityDirection) return;

            if (redirectTurnSpeed <= 0f)
            {
                gravityDirection = targetGravityDirection;
                return;
            }

            gravityDirection = Vector3.RotateTowards(
                gravityDirection,
                targetGravityDirection,
                redirectTurnSpeed * Mathf.Deg2Rad * Time.fixedDeltaTime,
                0f
            ).normalized;
        }

        private void HandleGravity()
        {
            if (!doGravity || IsGravityDisabled)
                return;

            Vector2 velocity = objectRb.linearVelocity;
            Vector2 down = gravityDirection;
            Vector2 lateral = new Vector2(-down.y, down.x);

            float gravityAxisSpeed = Vector2.Dot(velocity, down);
            float lateralSpeed = Vector2.Dot(velocity, lateral);

            float multiplier;
            if (jumpCut && gravityAxisSpeed < 0)
                multiplier = jumpCutMultiplier;
            else if (isHovering && gravityAxisSpeed < 0)
                multiplier = hoverMultiplier;
            else
                multiplier = (gravityAxisSpeed > 0 ? fallMultiplier : riseMultiplier);

            if (Mathf.Abs(gravityAxisSpeed) < apexThreshold)
                multiplier *= apexHangMultiplier;

            gravityAxisSpeed += gravityStrength * multiplier * Time.fixedDeltaTime;
            gravityAxisSpeed = Mathf.Clamp(gravityAxisSpeed, -upwardTerminalVelocity, terminalVelocity);

            objectRb.linearVelocity = (down * gravityAxisSpeed) + (lateral * lateralSpeed);
        }

        #region Public Modification API
        public void SetJumpCut(bool value) => jumpCut = value;
        public void SetDoGravity(bool value) => doGravity = value;

        public void SetTargetJumpHeight(float height)
        {
            targetJumpHeight = height;
            CalculateKinematics();
        }

        public void SetTimeToJumpApex(float time)
        {
            timeToJumpApex = time;
            CalculateKinematics();
        }

        public void SetGravityStrength(float value)
        {
            if (value < 0) { ErrorMessage("Gravity strength"); return; }
            gravityStrength = value;
        }

        public void SetFallMultiplier(float value)
        {
            if (value < 0) { ErrorMessage("Fall multiplier"); return; }
            fallMultiplier = value;
        }

        public void SetTerminalVelocity(float value)
        {
            if (value < 0) { ErrorMessage("Terminal velocity"); return; }
            terminalVelocity = value;
        }

        public void SetRiseMultiplier(float value)
        {
            if (value < 0) { ErrorMessage("Rise multiplier"); return; }
            riseMultiplier = value;
        }

        public void SetJumpCutMultiplier(float value)
        {
            if (value < 0) { ErrorMessage("Jump cut multiplier"); return; }
            jumpCutMultiplier = value;
        }

        public void SetGravityDirection(Vector2 newDown, bool instant = true)
        {
            Vector2 normalized = newDown.normalized;
            if (targetGravityDirection == normalized)
                return;

            objectRb.linearVelocity = Vector2.zero;
            targetGravityDirection = normalized;
            if (instant || redirectTurnSpeed <= 0f)
                gravityDirection = targetGravityDirection;
        }

        public void ResetGravityDirection(bool instant = true) => SetGravityDirection(Vector2.down, instant);
        #endregion

        public void SetHovering(bool value) => isHovering = value;

        public void PushGravityZone(GravityZones zone)
        {
            activeZones.Add(zone);
            ApplyTopZone();
        }

        public void PopGravityZone(GravityZones zone)
        {
            activeZones.Remove(zone);
            ApplyTopZone();
        }

        public void ApplyTopZone()
        {
            if (activeZones.Count > 0)
                SetGravityDirection(activeZones[^1].VectorDirection, true);
            else
                ResetGravityDirection();
        }


        //IEnumerator RotateObject(float duration)
        //{
        //}

        #region Editor Only Validation
#if UNITY_EDITOR
        private void OnValidate()
        {
            CheckInspectorSettings();
        }

        private bool CheckInspectorSettings()
        {
            bool hasInvalidSettings = false;

            if (targetJumpHeight < 0) { ErrorMessage("Target jump height"); hasInvalidSettings = true; }
            if (timeToJumpApex < 0) { ErrorMessage("Time to jump apex"); hasInvalidSettings = true; }
            if (terminalVelocity < 0) { ErrorMessage("Terminal velocity"); hasInvalidSettings = true; }
            if (riseMultiplier < 0) { ErrorMessage("Rise multiplier"); hasInvalidSettings = true; }
            if (fallMultiplier < 0) { ErrorMessage("Fall multiplier"); hasInvalidSettings = true; }
            if (jumpCutMultiplier < 0) { ErrorMessage("Jump cut multiplier"); hasInvalidSettings = true; }
            if (apexHangMultiplier < 0) { ErrorMessage("Apex hang multiplier"); hasInvalidSettings = true; }
            if (apexThreshold < 0) { ErrorMessage("Apex threshold"); hasInvalidSettings = true; }
            if (redirectTurnSpeed < 0) { ErrorMessage("Redirect turn speed"); hasInvalidSettings = true; }

            if (gravityDirection == Vector2.zero)
            {
                Debug.LogError("<color=purple>Gravity direction</color> <color=red>must not be Vector2.zero.</color>");
                hasInvalidSettings = true;
            }

            return hasInvalidSettings;
        }
#endif
        #endregion
    }
    public interface IGravityDisabler { }
}