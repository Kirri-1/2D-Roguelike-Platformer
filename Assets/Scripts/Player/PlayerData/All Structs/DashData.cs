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
        [JsonProperty("MaxDashSpeed")]
        [SerializeField]
        float maxDashSpeed; // Maximum limit for dash speed
        [JsonIgnore]
        public float DashSpeed => dashSpeed;
        [JsonIgnore]
        public float MaxDashSpeed => maxDashSpeed;


        [JsonProperty("DashDuration")]
        [SerializeField]
        float dashDuration;
        [JsonProperty("MaxDashDuration")]
        [SerializeField]
        float maxDashDuration; // Maximum limit for dash duration
        [JsonIgnore]
        public float DashDuration => dashDuration;
        [JsonIgnore]
        public float MaxDashDuration => maxDashDuration;

        public StatBuffs dashSpeedBuff;
        public StatBuffs dashDurationBuff;

        public void ModifySpeed(float amount, MathEnums.MathOperation modifier)
        {
            MathEnums.ApplyMathOperation(ref dashSpeed, amount, modifier, true, MaxDashSpeed);
            dashSpeed = Mathf.Clamp(dashSpeed, 0f, maxDashSpeed); // Ensure dashSpeed doesn't go below 0 or above maxDashSpeed
        }

        public void IncreaseMaxDashCharge(int amount)
        {
            dashStruct.IncreaseMaxCharge(amount);
        }

        public void ModifyDuration(float amount, MathEnums.MathOperation modifier)
        {
            MathEnums.ApplyMathOperation(ref dashDuration, amount, modifier, true, MaxDashDuration);
            dashDuration = Mathf.Clamp(dashDuration, 0f, maxDashDuration); // Ensure dashDuration doesn't go below 0 or above maxDashDuration
        }

        public void Unlock() => dashStruct.Unlock();

        public void SetDefaults()
        {
            dashSpeed = 20f;
            dashDuration = 0.2f;
            maxDashSpeed = 100f;
            maxDashDuration =10f;
            dashStruct.SetDefaults(1, 50);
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