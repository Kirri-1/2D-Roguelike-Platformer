using UnityEngine;

namespace Player.Movement.AdditionalAbilities
{
    public class WallStateComponent : MonoBehaviour
    {
        public enum WallStateType
        {
            None,
            Hold,
            Sliding,
            Jump
        }

        [SerializeField]
        private WallStateType wallState;
        public WallStateType WallState=> wallState;

        public void SetWallState(WallStateType newState) => wallState = newState;
        public void ResetWallState() => wallState = WallStateType.None;
    }
}
