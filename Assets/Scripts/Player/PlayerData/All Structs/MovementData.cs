using Newtonsoft.Json;
using UnityEngine;
using ProjectSystems.MathEnums;

[System.Serializable]
public struct MovementData
{
    [JsonProperty("MovementSpeed")]
    [SerializeField]
    float movementSpeed;
    [JsonIgnore]
    public float MovementSpeed => movementSpeed;

    [JsonProperty("IsUnlocked")]
    [SerializeField]
    bool isUnlocked;
    [JsonIgnore]
    public bool IsUnlocked => isUnlocked;

    public StatBuffs movementSpeedBuff;

    public void ModifyMovementSpeed(float amount, MathEnums.MathOperation modifier)
    {
        MathEnums.ApplyMathOperation(ref movementSpeed, amount, modifier);
        movementSpeed = Mathf.Max(movementSpeed, 0f); // Ensure movementSpeed doesn't go below 0
    }

    public void Unlock() => isUnlocked = true;
    public void Lock() => isUnlocked = false;

    public void SetDefaults()
    {
        movementSpeed = 10f;
        isUnlocked = true;
    }

    public float TotalSpeed(MathEnums.MathOperation modifier = MathEnums.MathOperation.Add)
    {
        float newSpeed = movementSpeed;

        float combinedBuffAmount = movementSpeedBuff.TotalBuffs(movementSpeed);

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
}
