using System.Collections.Generic;
using UnityEngine;

namespace Systems.Gravity
{

    //TO DO: Think about if i want to use Orbit or not. If not, delete orbit code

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
        [Tooltip("The maximum downward terminal velocity magnitude the object can reach.")]
        private float terminalVelocity = 20f;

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
        [Tooltip("The normalized direction vector pointing towards the source of gravity.")]
        private Vector2 sourceOfGravity = Vector2.down;
        public Vector2 SourceOfGravity => sourceOfGravity;

        [SerializeField]
        [Tooltip("The transform representing the point source of gravity.")]
        private Transform gravitySourceTransform;
        public Transform GravitySourceTransform => gravitySourceTransform;

        private Rigidbody2D objectRb;
        private readonly HashSet<IGravityDisabler> gravityDisablers = new HashSet<IGravityDisabler>();

        [SerializeField]
        private bool hasCheckedInvalidSettings = false;

        public enum GravityType
        {
            Directional,
            PointSource
        }
        [Header("Gravity Type Settings")]
        [SerializeField]
        [Tooltip("The type of gravity to apply. Directional gravity uses a constant direction vector, while point source gravity is directed towards a specific point in space.")]
        private GravityType gravityType = GravityType.Directional;
        public GravityType CurrentGravityType => gravityType;

        public enum PointGravityBehavior
        {
            SnapToCenter,
            OrbitDamped
        }
        public PointGravityBehavior CurrentPointBehavior => pointBehavior;

        [Header("Point Source Modifiers")]

        [SerializeField]
        [Tooltip("Controls how the object behaves when pulled toward a point source.")]
        private PointGravityBehavior pointBehavior = PointGravityBehavior.SnapToCenter;

        [SerializeField]
        [Tooltip("The distance threshold at which the object snaps to the point source and stops pulling. Used in SnapToCenter mode.")]
        private float captureRadius = 0.2f;

        [SerializeField]
        [Range(0f, 1f)]
        [Tooltip("How much velocity is retained per frame when orbiting a point source. Used in OrbitDamped mode.")]
        private float pointOrbitDamping = 0.98f;

        [SerializeField]
        [Tooltip("The flat velocity speed used to pull the object in SnapToCenter mode.")]
        private float snapTractorSpeed = 2.0f;

        [SerializeField]
        [Tooltip("An extra force multiplier applied to the gravity strength when pulling objects in OrbitDamped mode.")]
        private float orbitPullMultiplier = 2.5f;
        [SerializeField]
        [Tooltip("The tangential velocity added to force the object to rotate around the point source instead of just dropping straight into it.")]
        private float orbitEquatorialVelocity = 5.0f;
        [SerializeField]
        [Tooltip("The constant movement speed used for point source behaviors.")]
        private float pointSourceSpeed = 5.0f;
        #endregion

        private void Awake()
        {
            objectRb = GetComponent<Rigidbody2D>();
            objectRb.gravityScale = 0f;
            hasCheckedInvalidSettings = false;
            CalculateKinematics();
            if (gravityType == GravityType.PointSource && pointBehavior == PointGravityBehavior.OrbitDamped)
            {
                SeedOrbitVelocity();
            }
        }

        private void FixedUpdate()
        {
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

        public void RemoveGravityDisabler(IGravityDisabler disabler)
        {
            if (gravityDisablers.Contains(disabler))
                gravityDisablers.Remove(disabler);
        }
        #endregion

        private Vector2 CalculateGravityDirection()
        {
            switch (gravityType)
            {
                case GravityType.PointSource:
                    if (gravitySourceTransform == null) return Vector2.down;

                    Vector2 directionToSource = (Vector2)gravitySourceTransform.position - (Vector2)transform.position;
                    float distance = directionToSource.magnitude;

                    if (distance < 0.001f)
                        return Vector2.zero;

                    return directionToSource / distance;

                case GravityType.Directional:
                default:
                    return sourceOfGravity.normalized;
            }
        }
        private void HandleGravity()
        {
            if (!doGravity || gravityDisablers.Count > 0)
                return;

            Vector2 finalVelocity = objectRb.linearVelocity;
            Vector2 gravityDirection = CalculateGravityDirection();

            if (gravityDirection == Vector2.zero)
            {
                objectRb.linearVelocity = Vector2.zero;
                return;
            }

            if (gravityType == GravityType.PointSource && gravitySourceTransform != null)
            {
                float distToCenter = Vector2.Distance(transform.position, gravitySourceTransform.position);

                if (pointBehavior == PointGravityBehavior.SnapToCenter)
                {
                    if (distToCenter <= captureRadius)
                    {
                        transform.position = gravitySourceTransform.position;
                        objectRb.linearVelocity = Vector2.zero;
                        return;
                    }
                    finalVelocity = (gravitySourceTransform.position - transform.position).normalized * pointSourceSpeed;
                }
                else
                {
                    Vector2 dir = ((Vector2)gravitySourceTransform.position - (Vector2)transform.position).normalized;
                    Vector2 tangent = new Vector2(-dir.y, dir.x);

                    float radialSpeed = Vector2.Dot(finalVelocity, dir);
                    float tangentialSpeed = Vector2.Dot(finalVelocity, tangent);

                    float pullStrength = Mathf.Clamp(1.0f / Mathf.Max(distToCenter, 0.1f), 0.1f, 1.0f);
                    radialSpeed += gravityStrength * orbitPullMultiplier * pullStrength * Time.fixedDeltaTime;

                    finalVelocity = (dir * radialSpeed) + (tangent * tangentialSpeed);
                    finalVelocity *= pointOrbitDamping;
                }
            }
            else
            {
                Vector2 lateralDirection = new Vector2(-gravityDirection.y, gravityDirection.x);
                float currentGravityVelocity = Vector2.Dot(finalVelocity, gravityDirection);
                float currentLateralVelocity = Vector2.Dot(finalVelocity, lateralDirection);

                float multiplier = (jumpCut && currentGravityVelocity < 0) ? jumpCutMultiplier : (currentGravityVelocity > 0 ? fallMultiplier : riseMultiplier);

                if (Mathf.Abs(currentGravityVelocity) < apexThreshold)
                    multiplier *= apexHangMultiplier;

                currentGravityVelocity += (gravityStrength * multiplier * Time.fixedDeltaTime);
                finalVelocity = (gravityDirection * currentGravityVelocity) + (lateralDirection * currentLateralVelocity);
            }

            finalVelocity = Vector2.ClampMagnitude(finalVelocity, terminalVelocity);
            objectRb.linearVelocity = finalVelocity;
        }
        public void SeedOrbitVelocity()
        {
            if (gravitySourceTransform == null) return;

            Vector2 dirToSource = ((Vector2)gravitySourceTransform.position - (Vector2)transform.position).normalized;
            Vector2 tangent = new Vector2(-dirToSource.y, dirToSource.x);

            float distToCenter = Vector2.Distance(transform.position, gravitySourceTransform.position);
            float pullStrength = Mathf.Clamp(1.0f / Mathf.Max(distToCenter, 0.1f), 0.1f, 1.0f);
            float acceleration = gravityStrength * orbitPullMultiplier * pullStrength;
            float stableOrbitSpeed = Mathf.Sqrt(distToCenter * acceleration);

            objectRb.linearVelocity += tangent * (stableOrbitSpeed * orbitEquatorialVelocity);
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

        public void SetSourceOfGravity(Vector2 newSource) => sourceOfGravity = newSource.normalized;
        public void ResetSourceOfGravity() => sourceOfGravity = Vector2.down;

        public void SetGravityType(GravityType newType) => gravityType = newType;
        public void ResetGravityType() => gravityType = GravityType.Directional;

        public void SetPointOfGravity(Transform newPoint, bool doSeed = false)
        {
            gravitySourceTransform = newPoint;
            if (!doSeed)
                return;
            if (gravitySourceTransform != null && pointBehavior == PointGravityBehavior.OrbitDamped)
            {
                SeedOrbitVelocity();
            }
        }
        public void ResetPointOfGravity() => gravitySourceTransform = null;

        public void SetPointGravityBehavior(PointGravityBehavior behavior) => pointBehavior = behavior;
        public void SetCaptureRadius(float value) => captureRadius = Mathf.Max(0f, value);
        public void SetPointOrbitDamping(float value) => pointOrbitDamping = Mathf.Clamp01(value);
        #endregion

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
            if (captureRadius < 0) { ErrorMessage("Capture radius"); hasInvalidSettings = true; }

            if (pointOrbitDamping < 0 || pointOrbitDamping > 1)
            {
                Debug.LogError("<color=purple>pointOrbitDamping</color> <color=red>must be between 0 and 1</color>");
                hasInvalidSettings = true;
            }

            if (sourceOfGravity == Vector2.zero && gravityType == GravityType.Directional)
            {
                Debug.LogError("A <color=purple>source of gravity</color> <color=red>must be assigned for directional gravity. Vector2.zero is not allowed.</color>");
                hasInvalidSettings = true;
            }

            if (gravitySourceTransform == null && gravityType == GravityType.PointSource)
            {
                Debug.LogError("A <color=purple>gravity source transform</color> <color=red>must be assigned for point source gravity.</color>");
                hasInvalidSettings = true;
            }
            return hasInvalidSettings;
        }
#endif
        #endregion
    }
    public interface IGravityDisabler { }
}