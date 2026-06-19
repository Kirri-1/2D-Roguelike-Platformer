using Level.Rules;
using Player.Movement.AdditionalAbilities.WallAbilities;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Player.Movement.AdditionalAbilities.WallAbilities.Climb
{
    public class WallClimb : AbstractWallComponent
    {
        [SerializeField]
        float climbSpeed = 5f; //MAKE THIS A STRUCT USING STATBUFFS (but no MovementStruct as it doesn't require charges)
        [SerializeField]
        int staminaCost = 0; //TODO: make this integer a static number that actually consumes a decent amount of stamina
        InputAction climbAction;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        protected override void Awake()
        {
            base.Awake();
            climbAction = inputManager.PlayerInput.Player.Movement; //reusing the movement input for climbing, since it only works when you're on a wall, so it won't interfere with normal movement
        }
        void Start()
        {

        }

        private void OnEnable()
        {
            climbAction.Enable();
        }

        private void OnDisable()
        {
            climbAction.Disable();
        }

        // Update is called once per frame
        protected override void Update()
        {
            base.Update();
        }

        protected override void OnCollisionEnter2D(Collision2D collision)
        {
            base.OnCollisionEnter2D(collision);
        }

        protected override void OnCollisionExit2D(Collision2D collision)
        {
            base.OnCollisionExit2D(collision);
        }


        void HandleWallClimb()
        {
            var levelVar = LevelRulesScript.Instance.MovementStruct();
        }
    }
}
