using DebugHelper.DebugListManagerN;
using Newtonsoft.Json;
using ProjectSystems.MathEnums;
using ProjectSystems.SaveSystems;
using UnityEngine;


//Currently a WIP. Complete when have less mental fog and more rested

//Moved away from Struct for this specific system so there's a single source of truth for it.
//Added "trueMaxCurrency" to allow maxCurrency to scale up to a certain point
public class PlayerCurrency : MonoBehaviour, IVersionedSaveData
{
    [Header("Currency Settings")]
    [JsonProperty("CurrentCurrency")]
    [SerializeField]
    [Tooltip("Amount of currency currently collected")]
    int currentCurrency;

    [JsonProperty("MaxCurrency")]
    [SerializeField]
    [Tooltip("Amount of currency allowed")]
    int maxCurrency;

    [JsonProperty("TrueMaxCurrency")]
    [SerializeField]
    [Tooltip("Highest MaxCurrency can be in total")]
    int trueMaxCurrency;


    [JsonIgnore]
    public int CurrentCurrency => currentCurrency;
    [JsonIgnore]
    public int MaxCurrency => maxCurrency;
    [JsonIgnore]
    public int TrueMaxCurrency => trueMaxCurrency;
    
    //currency should save it's own, and pull from it's own. will work on that another time
    public const int CurrentSaveVersion = 1;
    private const string SaveFileName = "playerCurrency.json";
    [Header("Save Meta")]
    public int saveVersion = CurrentSaveVersion;
    public int SaveVersion { get => saveVersion; set => saveVersion = value; }


    public void ResetCurrency() => currentCurrency = 0;
    public void AddCurrency(int amount = 1, MathEnums.MathOperation operation = MathEnums.MathOperation.Add)
    {
        amount = Mathf.Max(amount, 0);
        switch (operation)
        {
            case MathEnums.MathOperation.Add:
                MathEnums.ApplyMathOperationInt(ref currentCurrency, amount, MathEnums.MathOperation.Add, true, maxCurrency);
                break;

            case MathEnums.MathOperation.Percentage:
                MathEnums.ApplyMathOperationInt(ref currentCurrency, amount, MathEnums.MathOperation.Percentage, true, maxCurrency);
                break;

            default:
                DebugListManager.Instance.SendDebugMessage(new DebugMessageStruct
                {
                    message = $"Invalid MathEnums.MathOperation",
                    category = DebugListManager.DebugCategory.Error,
                    channelName = "Currency",
                    sourceComponent = this,
                    gameObject = null
                });
                break;
         }
    }

    public void RemoveCurrency(int amount = 1)
    {
        amount = Mathf.Max(amount, 0);
        MathEnums.ApplyMathOperationInt(ref currentCurrency, amount, MathEnums.MathOperation.Subtract);
    }

    public void IncreaseMaxCurrency(int amount = 1, MathEnums.MathOperation operation = MathEnums.MathOperation.Add)
    {
        switch (operation)
        {
            case MathEnums.MathOperation.Add:
                MathEnums.ApplyMathOperationInt(ref maxCurrency, amount, MathEnums.MathOperation.Add, true, trueMaxCurrency);
                break;

            case MathEnums.MathOperation.Percentage:
                MathEnums.ApplyMathOperationInt(ref maxCurrency, amount, MathEnums.MathOperation.Percentage, true, trueMaxCurrency);
                break;
        }
    }

    public void RecoverCurrency(int amount = 1)   //if it's used, which idk if it will be, could be useful for a small little easter egg or something. will probably get rid of later though
    {
        if (amount <= 0)
            return;
        currentCurrency = Mathf.Max(currentCurrency - amount, 0);
    }

    public void SetCurrencyDefaults(int defaultCharges)
    {
        maxCurrency = defaultCharges;
        currentCurrency = 0;
    }

    public bool HasEnoughCurrency(int costAmount)
    {
        return currentCurrency <= costAmount;
    }


    public bool SetCharge(int newCurrency)
    {
        if (newCurrency < 0 || newCurrency > maxCurrency)
        {
            DebugListManager.Instance.SendDebugMessage(new DebugMessageStruct
            {
                message = $"Attempted to set charge to {newCurrency}, which is out of bounds (0-{maxCurrency}).",
                channelName = "ChargeSetting",
                category = DebugListManager.DebugCategory.Error
            });
            return false;
        }
        currentCurrency = newCurrency;
        return true;
    }
}