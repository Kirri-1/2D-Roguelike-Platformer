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
        [JsonIgnore]
        public float JumpForce => jumpForce;

        public StatBuffs jumpForceBuff;

        public void ModifyJumpForce(float amount, MathEnums.MathOperation modifier)
        {
            MathEnums.ApplyMathOperation(ref jumpForce, amount, modifier);
        }

        public void IncreaseCharge(int amount)
        {
            jumpStruct.IncreaseCharge(amount);
        }
        public void Unlock() => jumpStruct.Unlock();

        public void SetDefaults()
        {
            jumpForce = 20f;
            jumpStruct.SetDefaults(1, true);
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
