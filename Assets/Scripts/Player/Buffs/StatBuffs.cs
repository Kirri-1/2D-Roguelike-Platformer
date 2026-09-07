using Newtonsoft.Json;
using UnityEngine;
using DebugHelper.DebugListManagerN;
using ProjectSystems.MathEnums;

[System.Serializable]
public struct StatBuffs
{
    [SerializeField]
    [JsonIgnore]
    float tempFlat;
    [JsonIgnore]
    public float TempFlat => tempFlat;
    [SerializeField]
    [JsonIgnore]
    float tempPercent;
    [JsonIgnore]
    public float TempPercent => tempPercent;

    [SerializeField]
    [JsonProperty("PermFlat")]
    float permFlat;
    [JsonIgnore]
    public float PermFlat => permFlat;
    [SerializeField]
    [JsonProperty("PermPercent")]
    float permPercent;
    [JsonIgnore]
    public float PermPercent => permPercent;

    public enum BuffValueType
    {
        Flat,
        Percent
    }

    public void ResetTempBuffs()
    {
        tempFlat = 0;
        tempPercent = 0;
    }


    public void ModifyPermBuff(float amount, BuffValueType type, MathEnums.MathOperation operation)
    {
        switch (type)
        {
            case BuffValueType.Flat:
                MathEnums.ApplyMathOperation(ref permFlat, amount, operation);
                break;
            case BuffValueType.Percent:
                MathEnums.ApplyMathOperation(ref permPercent, amount, operation);
                break;
            default:
                DebugListManager.Instance.SendDebugMessage(new DebugMessageStruct
                {
                    message = "Unknown BuffValueType: " + type,
                    sourceComponent = null,
                    category = DebugListManager.DebugCategory.Assert,
                    channelName = "StatBuffs"
                });
                break;
        }
        permFlat = Mathf.Clamp(permFlat, 0f, 999999f);
        permPercent = Mathf.Clamp(permPercent, 0f, 999999f);
    }

    public void ModifyTempBuff(float amount, BuffValueType type, MathEnums.MathOperation operation)
    {
        switch (type)
        {
            case BuffValueType.Flat:
                MathEnums.ApplyMathOperation(ref tempFlat, amount, operation);
                break;
            case BuffValueType.Percent:
                MathEnums.ApplyMathOperation(ref tempPercent, amount, operation);
                break;
            default:
                DebugListManager.Instance.SendDebugMessage(new DebugMessageStruct
                {
                    message = "Unknown BuffValueType: " + type,
                    sourceComponent = null,
                    category = DebugListManager.DebugCategory.Assert,
                    channelName = "StatBuffs"
                });
                break;
        }
        tempFlat = Mathf.Clamp(tempFlat, 0f, 999999f);
        tempPercent = Mathf.Clamp(tempPercent, 0f, 999999f);
    }

    public void ResetPermBuffs()
    {
        permFlat = 0;
        permPercent = 0;
    }

    public float TotalBuffs(float baseValue)
    {
        float totalFlat = permFlat + tempFlat;
        float totalPercent = permPercent + tempPercent;

        float modificationAmount = totalFlat;

        if (totalPercent != 0)
            modificationAmount += (baseValue + totalFlat) * (totalPercent / 100f);

        return modificationAmount;
    }
}
