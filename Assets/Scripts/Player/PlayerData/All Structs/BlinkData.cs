using Newtonsoft.Json;
using UnityEngine;
using Player.Movement.Structs;
using ProjectSystems.MathEnums;

[System.Serializable]
public struct BlinkData
{
    public MovementStruct blinkStruct;
    [JsonProperty("BlinkDistance")]
    [SerializeField]
    float blinkDistance;
    [JsonProperty("MaxBlinkDistance")]
    [SerializeField]
    float maxBlinkDistance; // Maximum limit for blink distance
    [JsonIgnore]
    public float BlinkDistance => blinkDistance;
    [JsonIgnore]
    public float MaxBlinkDistance => maxBlinkDistance;

    [JsonProperty("BlinkDuration")]
    [SerializeField]
    float blinkDuration;
    [JsonProperty("MaxBlinkDuration")]
    [SerializeField]
    float maxBlinkDuration; // Maximum limit for blink duration
    [JsonIgnore]
    public float BlinkDuration => blinkDuration;
    [JsonIgnore]
    public float MaxBlinkDuration => maxBlinkDuration;

    [JsonProperty("BlinkDistanceCheck")]
    [SerializeField]
    float blinkDistanceCheck;
    [JsonProperty("MaxBlinkDistanceCheck")]
    [SerializeField]
    float maxBlinkDistanceCheck; // Maximum limit for blink distance check
    [JsonIgnore]
    public float BlinkDistanceCheck => blinkDistanceCheck;
    [JsonIgnore]
    public float MaxBlinkDistanceCheck => maxBlinkDistanceCheck;

    public StatBuffs blinkDistanceBuff;

    public void ModifyDistance(float amount, MathEnums.MathOperation modifier)
    {
        MathEnums.ApplyMathOperation(ref blinkDistance, amount, modifier);
        blinkDistance = Mathf.Clamp(blinkDistance, 0f, maxBlinkDistance); // Ensure blinkDistance doesn't go below 0 or above maxBlinkDistance
    }
    public void IncreaseCharge(int amount)
    {
        blinkStruct.IncreaseCharge(amount);
    }

    public void ModifyDistanceCheck(float amount, MathEnums.MathOperation modifier)
    {
        MathEnums.ApplyMathOperation(ref blinkDistanceCheck, amount, modifier);
        blinkDistanceCheck = Mathf.Clamp(blinkDistanceCheck, 0f, maxBlinkDistanceCheck); // Ensure blinkDistanceCheck doesn't go below 0 or above maxBlinkDistanceCheck
    }

    public void Unlock() => blinkStruct.Unlock();

    public void SetDefaults()
    {
        blinkDistance = 10f;
        blinkDuration = 0.3f;
        blinkDistanceCheck = 5f;
        maxBlinkDuration = 5f;
        maxBlinkDistance = 20f;
        maxBlinkDistanceCheck = 20f;
        blinkStruct.SetDefaults(1, 50);
    }

    public float TotalDistance(MathEnums.MathOperation modifier = MathEnums.MathOperation.Add)
    {
        float newDistance = blinkDistance;

        float combinedBuffAmount = blinkDistanceBuff.TotalBuffs(blinkDistance);

        switch (modifier)
        {
            case MathEnums.MathOperation.Add:
                newDistance += combinedBuffAmount;
                break;

            case MathEnums.MathOperation.Override:
                newDistance = combinedBuffAmount;
                break;

            default:
                Debug.LogError("Unhandled MathOperation in TotalDistance");
                break;
        }
        return newDistance;
    }

    public int MaxCharges() => blinkStruct.MaxCharges;
    public int CurrentCharge() => blinkStruct.CurrentCharge;
}
