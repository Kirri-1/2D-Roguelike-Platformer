using Newtonsoft.Json;
using UnityEngine;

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

    public void ModifyTempFlat (float amount, MathEnums.MathOperation operation)
    {
        MathEnums.ApplyMathOperation(ref tempFlat, amount, operation);
    }
    public void ModifyTempPercent(float amount, MathEnums.MathOperation operation)
    {
        MathEnums.ApplyMathOperation(ref tempPercent, amount, operation);
    }

    public void ResetTempBuffs()
    {
        tempFlat = 0;
        tempPercent = 0;
    }

    public void ModifyPermFlat(float amount, MathEnums.MathOperation operation)
    {
        MathEnums.ApplyMathOperation(ref permFlat, amount, operation);
    }

    public void ModifyPermPercent(float amount, MathEnums.MathOperation operation)
    {
        MathEnums.ApplyMathOperation(ref permPercent, amount, operation);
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
