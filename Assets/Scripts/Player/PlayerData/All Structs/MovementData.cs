using Newtonsoft.Json;
using UnityEngine;
using ProjectSystems.MathEnums;
using DebugHelper.DebugListManagerN;

[System.Serializable]
public struct MovementData
{
    [Header("Movement Speed")]
    [JsonProperty("MovementSpeed")]
    [SerializeField]
    float movementSpeed;
    [JsonIgnore]
    public float MovementSpeed => movementSpeed;
    [SerializeField]
    [JsonProperty("MaxMovementSpeed")]
    float maxMovementSpeed;
    public float MaxMovementSpeed => maxMovementSpeed;


    [JsonProperty("IsUnlocked")]
    [SerializeField]
    bool isUnlocked;
    [JsonIgnore]
    public bool IsUnlocked => isUnlocked;

    public StatBuffs movementSpeedBuff;

    public void ModifyMovementSpeed(float amount, MathEnums.MathOperation modifier)
    {
        MathEnums.ApplyMathOperation(ref movementSpeed, amount, modifier, true, MaxMovementSpeed);
        movementSpeed = Mathf.Max(movementSpeed, 0f); // Ensure movementSpeed doesn't go below 0
    }

    public void Unlock() => isUnlocked = true;
    public void Lock() => isUnlocked = false;

    public void SetDefaults()
    {
        movementSpeed = 10f;
        maxMovementSpeed = 20f;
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
                DebugListManager.Instance.SendDebugMessage(new DebugMessageStruct
                {
                    message = "Math operation was not a valid operation for the current context (MovementSpeed)! (MovementData)",
                    category = DebugListManager.DebugCategory.Error,
                    channelName = "Movement",
                    sourceComponent = null,
                    gameObject = null
                });
                break;
        }
        newSpeed = Mathf.Clamp(newSpeed, 1f, maxMovementSpeed);
        return newSpeed;
    }
}
