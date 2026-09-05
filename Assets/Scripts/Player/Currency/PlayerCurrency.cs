using DebugHelper.DebugListManagerN;
using Newtonsoft.Json;
using ProjectSystems.MathEnums;
using UnityEngine;


//Currently a WIP. Complete when have less mental fog and more rested

public class PlayerCurrency : MonoBehaviour
{
    [SerializeField]
    [Tooltip("The amount of currency the player has")]
    private int currentCurrency;
    public int CurrentCurrency => currentCurrency;

    [SerializeField]
    [Tooltip("The max amount of currency a player can have at any given time")]
    private int maxCurrency;
    public int MaxCurrency=> maxCurrency;

    public void AddCurrency(int amount)
    {

        currentCurrency = Mathf.Max(currentCurrency, maxCurrency);
    }
    
    public void RemoveCurrency(int amount)
    {
        if (amount >= 0)
            DebugListManager.Instance.SendDebugMessage(new DebugMessageStruct
            {
                message = "Amount cannot be 0 or higher!",
                category = DebugListManager.DebugCategory.Error,
                channelName = "Player Currency",
                sourceComponent = this
            });
        currentCurrency = Mathf.Min(currentCurrency - amount, 0);
    }
}

[System.Serializable]
public struct CurrencyStruct
{
    [JsonProperty("MaxCurrency")]
    [SerializeField]
    int maxCurrency;
    [JsonIgnore]
    public int MaxCurrency => maxCurrency;
    [JsonProperty("CurrentCurrency")]
    [SerializeField]
    int currentCurrency;
    [JsonIgnore]
    public int CurrentCurrency => currentCurrency;



    public void ResetCurrency() => currentCurrency = 0;
    public void AddCurrency(int amount = 1)
    {
        amount = Mathf.Max(amount, 0);
        currentCurrency = Mathf.Min(currentCurrency + amount, maxCurrency);
    }

    public void RemoveCurrency(int amount = 1)
    {
        amount = Mathf.Max(amount, 0);
        currentCurrency = Mathf.Max(currentCurrency - amount, 0);
    }

    public void IncreaseMaxCurrency(int amount = 1)
    {
        maxCurrency += amount;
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

[System.Serializable]
public struct CurrencyData
{
    public CurrencyStruct currencyStruct;

    [SerializeField]
    [Tooltip("The multiplier buffs of a player")]
    private StatBuffs currencyBuffs;
    public StatBuffs CurrencyBuffs => currencyBuffs;


    public void AddCurrency(int amount)
    {
        currencyStruct.AddCurrency(amount);
    }

    public void SetDefaults()
    {
        currencyStruct.SetCurrencyDefaults(100);
    }
}