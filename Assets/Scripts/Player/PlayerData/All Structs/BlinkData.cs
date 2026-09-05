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
    [JsonIgnore]
    public float BlinkDistance => blinkDistance;

    [JsonProperty("BlinkDuration")]
    [SerializeField]
    float blinkDuration;
    [JsonIgnore]
    public float BlinkDuration => blinkDuration;

    [JsonProperty("BlinkDistanceCheck")]
    [SerializeField]
    float blinkDistanceCheck;
    [JsonIgnore]
    public float BlinkDistanceCheck => blinkDistanceCheck;

    public StatBuffs blinkDistanceBuff;

    public void ModifyDistance(float amount, MathEnums.MathOperation modifier)
    {
        MathEnums.ApplyMathOperation(ref blinkDistance, amount, modifier);
    }
    public void IncreaseCharge(int amount)
    {
        blinkStruct.IncreaseCharge(amount);
    }

    public void ModifyDistanceCheck(float amount, MathEnums.MathOperation modifier)
    {
        MathEnums.ApplyMathOperation(ref blinkDistanceCheck, amount, modifier);
    }

    public void Unlock() => blinkStruct.Unlock();

    public void SetDefaults()
    {
        blinkDistance = 10f;
        blinkDuration = 0.3f;
        blinkDistanceCheck = 5f;
        blinkStruct.SetDefaults(1);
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
