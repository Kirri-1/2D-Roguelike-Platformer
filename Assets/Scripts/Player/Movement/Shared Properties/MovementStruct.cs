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

        [JsonProperty("TempCharge")]
        [SerializeField]
        int tempCharge; //with tempCharge, temporary upgrades throughout levels are possible, potentially via in level shops (with the either the same currency as unlocking, or different currency you accumulate over levels)
                        //Got the idea from Astral Ascent's "Stone Altar" where it gives you buffs if you have 3 or 5 keys (depending on the level) needed to unlock it, and are able to choose 1 of 3 buffs,
                        //unless you have a very specific passive buff that changes these into a different thing, where it gives you all 3, but each one is a random buff (I think it's cool, so maybe I could do something similar?)
                        //however, tempCharges should ALWAYS be reset to 0 upon loading in a level, unless it's at a save point within the level (player exited and came back within the same level). so always on first loading into a level.
        [JsonIgnore]
        public int TempCharge => tempCharge;

        public bool HasCharges => currentCharge < (maxCharges + tempCharge); //tempCharges should be included in this particular calculation simply because tempCharges "raise" the cap for that specific level
                                                                             //including the levels own cap, which is shown below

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

        public void IncreaseMaxCharge(int amount = 1)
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

        public void IncreaseTempCharge(int amount = 1)
        {
            amount = Mathf.Max(amount, 0);
            tempCharge += amount;
        }

        public void ResetTempCharge()
        {
            tempCharge = 0;
        }

        public void Unlock() => isUnlocked = true;
        public void Lock() => isUnlocked = false;

        public void SetDefaults(int defaultCharges, int _trueMaxCharges, bool unlock = false)
        {
            maxCharges = defaultCharges;
            currentCharge = 0;
            trueMaxCharges = _trueMaxCharges;
            isUnlocked = unlock;
            tempCharge = 0;
        }

        public bool CanUseAbility(int levelMaxCharges)
        {
            if (!isUnlocked) return false;
            int maxAllowed = Mathf.Min(levelMaxCharges, maxCharges);
            if (currentCharge >= maxAllowed + tempCharge)
                return false; //tempCharge purposefully allows going over maxAllowed by {tempCharge} amount, whether player's own cap, or level cap. should reward exploration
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
            if (newCharge < 0 || newCharge > maxCharges + tempCharge)
            {
                DebugListManager.Instance.SendDebugMessage(new DebugMessageStruct
                {
                    message = $"Attempted to set charge to {newCharge}, which is out of bounds (0-{maxCharges + tempCharge}).",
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
