using UnityEngine;
using DebugHelper.DebugListManagerN;

namespace Player.PowerUps.Blockers
{
    public class BlinkBlocker : MonoBehaviour
    {
        public enum BlockType
        {
            None,
            HardBlock,
            SoftBlock //potentiall name this better, essentially this is a block that will stop the blink at the wall, but not cancel it entirely
        }

        [SerializeField]
        [Tooltip("Controls whether a blink will stop at the wall, or will cancel the blink entirely")]
        private BlockType blockType = BlockType.HardBlock;
        public BlockType BlockerType => blockType;

        public void ChangeBlockType(BlockType newType)
        {
            if (newType == blockType)
            {
                DebugListManager.Instance.SendDebugMessage(new DebugMessageStruct
                {
                    message = $"BlinkBlocker: BlockType is already {newType}, no change made.",
                    channelName = "BlinkBlocker",
                    category = DebugListManager.DebugCategory.Warning,
                    sourceComponent = this
                });
                return;
            }
            blockType = newType;
        }
    }
}
