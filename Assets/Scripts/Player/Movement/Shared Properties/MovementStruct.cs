using Newtonsoft.Json;
using UnityEngine;
using DebugHelper.DebugListManagerN;


namespace Player.Movement.Structs
{
    [System.Serializable]
    public struct MovementStruct
    {
        [JsonProperty("MaxCharges")]
        [SerializeField]
        int maxCharges;
        [JsonIgnore]
        public int MaxCharges => maxCharges;

        [JsonProperty("TrueMaxCharges")]
        [SerializeField]
        int trueMaxCharges;
        [JsonIgnore]
        public int TrueMaxCharges => trueMaxCharges;

        [JsonProperty("CurrentCharge")]
        [SerializeField]
        int currentCharge;
        [JsonIgnore]
        public int CurrentCharge => currentCharge;

        public bool HasCharges => currentCharge < maxCharges;

        [JsonProperty("IsUnlocked")]
        [SerializeField]
        bool isUnlocked;
        [JsonIgnore]
        public bool IsUnlocked => isUnlocked;

        public void ResetCharges() => currentCharge = 0;
        public void ConsumeCharge(int amount = 1)
        {
            amount = Mathf.Max(amount, 0);
            currentCharge = Mathf.Min(currentCharge + amount, maxCharges);
        }

        public void IncreaseCharge(int amount = 1)
        {
            amount = Mathf.Max(amount, 0);
            maxCharges = Mathf.Min(trueMaxCharges, maxCharges + amount);
        }

        public void RecoverCharge(int amount = 1)
        {
            if (amount <= 0)
                return;
            currentCharge = Mathf.Max(currentCharge - amount, 0);
        }

        public void Unlock() => isUnlocked = true;
        public void Lock() => isUnlocked = false;

        public void SetDefaults(int defaultCharges, int _trueMaxCharges, bool unlock = false)
        {
            maxCharges = defaultCharges;
            currentCharge = 0;
            trueMaxCharges = _trueMaxCharges;
            isUnlocked = unlock;
        }

        public bool CanUseAbility(int levelMaxCharges)
        {
            if (!isUnlocked) return false;
            int maxAllowed = Mathf.Min(levelMaxCharges, maxCharges);
            if (currentCharge >= maxAllowed) return false;
            if (DebugListManager.Instance == null)
                Debug.LogError("DebugListManager is null.");
            else
            {
                DebugListManager.Instance.SendDebugMessage(new DebugMessageStruct
                {
                    message = $"Ability can be used. Current charge: {currentCharge}, Max allowed: {maxAllowed}",
                    channelName = "AbilityUsage",
                    category = DebugListManager.DebugCategory.Info
                });
            }
            //Debug.Log($"Allowed charges: {maxAllowed}. Current: {currentCharge}");
            return true;
        }

        public bool SetCharge(int newCharge)
        {
            if (newCharge < 0 || newCharge > maxCharges)
            {
                DebugListManager.Instance.SendDebugMessage(new DebugMessageStruct
                {
                    message = $"Attempted to set charge to {newCharge}, which is out of bounds (0-{maxCharges}).",
                    channelName = "ChargeSetting",
                    category = DebugListManager.DebugCategory.Error
                });
                return false;
            }
            currentCharge = newCharge;
            return true;
        }

        public int GetCurrentChargesLeft(int levelMaxCharges)
        {
            int maxAllowed = Mathf.Min(levelMaxCharges, maxCharges);
            return Mathf.Max(maxAllowed - currentCharge, 0);
        }
    }
}
