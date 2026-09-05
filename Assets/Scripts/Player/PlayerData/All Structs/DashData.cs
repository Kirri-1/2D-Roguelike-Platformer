using Newtonsoft.Json;
using UnityEngine;
using ProjectSystems.MathEnums;

namespace Player.Movement.Structs
{
    [System.Serializable]
    public struct DashData
    {
        public MovementStruct dashStruct;
        [JsonProperty("DashSpeed")]
        [SerializeField]
        float dashSpeed;
        [JsonIgnore]
        public float DashSpeed => dashSpeed;
        [JsonProperty("DashDuration")]
        [SerializeField]
        float dashDuration;
        [JsonIgnore]
        public float DashDuration => dashDuration;

        public StatBuffs dashSpeedBuff;
        public StatBuffs dashDurationBuff;

        public void ModifySpeed(float amount)
        {
            dashSpeed += amount;
        }

        public void IncreaseCharge(int amount)
        {
            dashStruct.IncreaseCharge(amount);
        }

        public void ModifyDuration(float amount)
        {
            dashDuration += amount;
        }

        public void Unlock() => dashStruct.Unlock();

        public void SetDefaults()
        {
            dashSpeed = 20f;
            dashDuration = 0.2f;
            dashStruct.SetDefaults(1);
        }

        public float TotalSpeed(MathEnums.MathOperation modifier = MathEnums.MathOperation.Add)
        {
            float newSpeed = dashSpeed;

            float combinedBuffAmount = dashSpeedBuff.TotalBuffs(dashSpeed);

            switch (modifier)
            {
                case MathEnums.MathOperation.Add:
                    newSpeed += combinedBuffAmount;
                    break;

                case MathEnums.MathOperation.Override:
                    newSpeed = combinedBuffAmount;
                    break;

                default:
                    Debug.LogError("Unhandled MathOperation in TotalSpeed");
                 break;
            }
            return newSpeed;
        }

        public float TotalDuration(MathEnums.MathOperation modifier = MathEnums.MathOperation.Add)
        {
            float newDuration = dashDuration;
            float combinedBuffAmount = dashDurationBuff.TotalBuffs(dashDuration);
            switch (modifier)
            {
                case MathEnums.MathOperation.Add:
                    newDuration += combinedBuffAmount;
                    break;

                case MathEnums.MathOperation.Override:
                    newDuration = combinedBuffAmount;
                    break;

                default:
                    Debug.LogError("Unhandled MathOperation in TotalDuration");
                    break;
            }
            return newDuration;
        }

        public int MaxCharges() => dashStruct.MaxCharges;
        public int CurrentCharge() => dashStruct.CurrentCharge;

    }
}