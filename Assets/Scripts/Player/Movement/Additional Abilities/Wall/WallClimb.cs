using UnityEngine;
namespace Player.Movement.AdditionalAbilities.WallAbilities.Slide
{
    public class WallSlide : AbstractWallComponent
    {
        [SerializeField]
        float slideSpeed = 2f; //MAKE THIS A STRUCT USING STATBUFFS

        protected override void Update()
        {
            base.Update();
        }

        private void FixedUpdate()
        {
            if (!IsCorrectWallState(WallStateComponent.WallStateType.Sliding))
                return;

            if (currentWall == null)
            {
                wallState.ResetWallState();
                return;
            }

            if (playerData.staminaData.HasStamina())
            {
                wallState.SetWallState(WallStateComponent.WallStateType.Hold);
                return;
            }

            playerRb.linearVelocity = new Vector2(playerRb.linearVelocity.x, -slideSpeed);
        }
    }
}