using UnityEngine;

namespace Player.PowerUps.Blockers
{
    public class BlinkBlocker : MonoBehaviour
    {
        public enum BlockType
        {
            None,
            TrueBlock,
            EnvironmentBlock //potentiall name this better, essentially this is a block that will stop the blink at the wall, but not cancel it entirely
        }

        [SerializeField]
        [Tooltip("Controls whether a blink will stop at the wall, or will cancel the blink entirely")]
        private BlockType blockType = BlockType.TrueBlock;
        public BlockType BlockerType => blockType;
    }
}
