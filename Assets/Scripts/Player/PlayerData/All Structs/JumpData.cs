using Newtonsoft.Json;
using UnityEngine;
using ProjectSystems.MathEnums;

namespace Player.Movement.Structs
{
    [System.Serializable]
    public struct JumpData
    {
        public MovementStruct jumpStruct;

        [JsonProperty("JumpForce")]
        [SerializeField]
        float jumpForce;
        [JsonProperty("MaxJumpForce")]
        [SerializeField]
        float maxJumpForce; // Maximum limit for jump force
        [JsonIgnore]
        public float JumpForce => jumpForce;
        [JsonIgnore]
        public float MaxJumpForce => maxJumpForce;

        public StatBuffs jumpForceBuff;

        public void ModifyJumpForce(float amount, MathEnums.MathOperation modifier)
        {
            MathEnums.ApplyMathOperation(ref jumpForce, amount, modifier, true, MaxJumpForce);
            jumpForce= Mathf.Clamp(jumpForce, 0f, maxJumpForce); // Ensure jumpForce doesn't go below 0 or above maxJumpForce
        }

        public void IncreaseMaxJumpCharge(int amount)
        {
            jumpStruct.IncreaseMaxCharge(amount);
        }
        public void Unlock() => jumpStruct.Unlock();

        public void SetDefaults()
        {
            jumpForce = 20f;
            maxJumpForce = 100f;
            jumpStruct.SetDefaults(1, 50, true);
        }

        public float TotalJumpForce(MathEnums.MathOperation modifier = MathEnums.MathOperation.Add)
        {
            float newForce = jumpForce;

            float combinedBuffAmount = jumpForceBuff.TotalBuffs(jumpForce);

            switch (modifier)
            {
                case MathEnums.MathOperation.Add:
                    newForce += combinedBuffAmount;
                    break;

                case MathEnums.MathOperation.Override:
                    newForce = combinedBuffAmount;
                    break;

                default:
                    Debug.LogError("Unhandled MathOperation in TotalJumpForce");
                    break;
            }
            return newForce;
        }

        public int MaxCharges() => jumpStruct.MaxCharges;
        public int CurrentCharge() => jumpStruct.CurrentCharge;
    }
}
