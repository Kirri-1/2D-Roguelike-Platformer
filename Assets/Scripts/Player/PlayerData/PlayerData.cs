using System;
using System.IO;
using UnityEngine;
using Newtonsoft.Json;
using Player.Movement.Structs;
using Player.Currency.Structs;
using Environment.Floors;
using DebugHelper.DebugListManagerN;

namespace Player.Data
{
    [System.Serializable]
    public class PlayerData : MonoBehaviour
    {
        public const int CurrentSaveVersion = 1;

        [Header("Save Meta")]
        public int saveVersion = CurrentSaveVersion;

        [Header("Movement Structs")]
        public BlinkData blinkData;
        public DashData dashData;
        public GravityData gravityData;
        public JumpData jumpData;
        public MovementData movementData;
        public StaminaData staminaData;
        [Header("Currency Struct")]
        public CurrencyData currencyData;
        [SerializeField]
        bool doSaveBool = true;
        [SerializeField]
        bool resetToDefaults = false;

        #region Reset Charges
        public void ResetAllCharges(Floor floor = null, Floor.RechargeableAbilitiesEnum? rechargeableAbilities = Floor.RechargeableAbilitiesEnum.All)
        {
            if(floor == null)
            {
                blinkData.blinkStruct.ResetCharges();
                dashData.dashStruct.ResetCharges();
                gravityData.gravityStruct.ResetCharges();
                jumpData.jumpStruct.ResetCharges();
                staminaData.staminaStruct.ResetCharges();
                DebugListManager.Instance.SendDebugMessage(new DebugMessageStruct
                {
                    message = "Floor was null during charge reset. Expected if triggered by a non-floor source (e.g. springs); if not, check floor detection.",
                    category = DebugListManager.DebugCategory.Warning,
                    channelName = "Default",
                    sourceComponent = this
                });
                return;
            }

            if (rechargeableAbilities == Floor.RechargeableAbilitiesEnum.All)
            {
                blinkData.blinkStruct.ResetCharges();
                dashData.dashStruct.ResetCharges();
                gravityData.gravityStruct.ResetCharges();
                jumpData.jumpStruct.ResetCharges();
                staminaData.staminaStruct.ResetCharges();
                DebugListManager.Instance.SendDebugMessage(new DebugMessageStruct
                {
                    message = "Allowed abilities = Floor.RechargeableAbilitiesEnum.All",
                    category = DebugListManager.DebugCategory.Info,
                    channelName = "Default",
                    sourceComponent = this
                });
                return;
            }

            DebugListManager.Instance.SendDebugMessage(new DebugMessageStruct
            {
                message = "Allowed abilities != Floor.RechargeableAbilitiesEnum.All, but was mixed through the other available enums",
                category = DebugListManager.DebugCategory.Info,
                channelName = "Default",
                sourceComponent = this
            });

            if (floor.HasFlags(Floor.RechargeableAbilitiesEnum.Jump))
                jumpData.jumpStruct.ResetCharges();

            if (floor.HasFlags(Floor.RechargeableAbilitiesEnum.Dash))
                dashData.dashStruct.ResetCharges();

            if (floor.HasFlags(Floor.RechargeableAbilitiesEnum.Blink))
                blinkData.blinkStruct.ResetCharges();

            if (floor.HasFlags(Floor.RechargeableAbilitiesEnum.Stamina))
                staminaData.staminaStruct.ResetCharges();

            if (floor.HasFlags(Floor.RechargeableAbilitiesEnum.Gravity))
                gravityData.gravityStruct.ResetCharges();

        }
        #endregion

        #region Recover Ability Charge
        public void RecoverAllCharges(int amount, Floor floor, Floor.RechargeableAbilitiesEnum? allowedAbilities = Floor.RechargeableAbilitiesEnum.All)
        {
            if (allowedAbilities == Floor.RechargeableAbilitiesEnum.All)
            {
                blinkData.blinkStruct.RecoverCharge(amount);
                dashData.dashStruct.RecoverCharge(amount);
                gravityData.gravityStruct.RecoverCharge(amount);
                jumpData.jumpStruct.RecoverCharge(amount);
                staminaData.staminaStruct.RecoverCharge(amount);
                return;
            }


            if (floor.HasFlags(Floor.RechargeableAbilitiesEnum.Jump))
                jumpData.jumpStruct.RecoverCharge(amount);

            if (floor.HasFlags(Floor.RechargeableAbilitiesEnum.Dash))
                dashData.dashStruct.RecoverCharge(amount);

            if (floor.HasFlags(Floor.RechargeableAbilitiesEnum.Blink))
                blinkData.blinkStruct.RecoverCharge(amount);

            if (floor.HasFlags(Floor.RechargeableAbilitiesEnum.Stamina))
                staminaData.staminaStruct.RecoverCharge(amount);

            if (floor.HasFlags(Floor.RechargeableAbilitiesEnum.Gravity))
                gravityData.gravityStruct.RecoverCharge(amount);

        }
#endregion

        #region Consume Ability Charge
        public void ConsumeAbilityCharge(int amount, Floor floor, Floor.RechargeableAbilitiesEnum? allowedAbilities = Floor.RechargeableAbilitiesEnum.All)
        {
            if (allowedAbilities == Floor.RechargeableAbilitiesEnum.All)
            {
                blinkData.blinkStruct.ConsumeCharge(amount);
                dashData.dashStruct.ConsumeCharge(amount);
                gravityData.gravityStruct.ConsumeCharge(amount);
                jumpData.jumpStruct.ConsumeCharge(amount);
                staminaData.staminaStruct.ConsumeCharge(amount);
                return;
            }


            if (floor.HasFlags(Floor.RechargeableAbilitiesEnum.Jump))
                jumpData.jumpStruct.ConsumeCharge(amount);

            if (floor.HasFlags(Floor.RechargeableAbilitiesEnum.Dash))
                dashData.dashStruct.ConsumeCharge(amount);

            if (floor.HasFlags(Floor.RechargeableAbilitiesEnum.Blink))
                blinkData.blinkStruct.ConsumeCharge(amount);

            if (floor.HasFlags(Floor.RechargeableAbilitiesEnum.Stamina))
                staminaData.staminaStruct.ConsumeCharge(amount);

            if (floor.HasFlags(Floor.RechargeableAbilitiesEnum.Gravity))
                gravityData.gravityStruct.ConsumeCharge(amount);

        }
        #endregion

        private void Awake()
        {
            bool hasData = LoadPlayerData();
            if (!hasData || resetToDefaults)
            {
                blinkData.SetDefaults();
                dashData.SetDefaults();
                gravityData.SetDefaults();
                jumpData.SetDefaults();
                movementData.SetDefaults();
                currencyData.SetDefaults();
                staminaData.SetDefaults();
                saveVersion = CurrentSaveVersion;
                bool saveSuccess = SavePlayerData();
                if (saveSuccess)
                {
                    Debug.Log("Player data initialized and saved successfully.");
                }
            }
            else if (saveVersion < CurrentSaveVersion)
            {
                MigrateSave();
            }
            if (doSaveBool)
                SavePlayerData();
        }

        private void MigrateSave()
        {

            saveVersion = CurrentSaveVersion;
            SavePlayerData();
            Debug.Log($"Player data migrated to save version {CurrentSaveVersion}.");
        }

        public bool SavePlayerData()
        {
            try
            {
                var saveData = new
                {
                    saveVersion,
                    blinkData,
                    dashData,
                    gravityData,
                    jumpData,
                    movementData,
                    currencyData,
                    staminaData
                };
                string jsonData = JsonConvert.SerializeObject(saveData, Formatting.Indented);
                File.WriteAllText(SaveSystem.FilePath, jsonData);
                return true;
            }
            catch (Exception ex)
            {
                Debug.LogError("Failed to save player data: " + ex.Message);
                return false;
            }
        }

        public bool LoadPlayerData()
        {
            try
            {
                if (File.Exists(SaveSystem.FilePath))
                {
                    string jsonData = File.ReadAllText(SaveSystem.FilePath);
                    JsonConvert.PopulateObject(jsonData, this);
                    return true;
                }
                else
                {
                    Debug.LogWarning("Player data file not found at: " + SaveSystem.FilePath);
                    return false;
                }
            }
            catch (Exception ex)
            {
                Debug.LogError("Failed to load player data: " + ex.Message);
                return false;//this will pretty much say if the load failed or succeeded in the future when it's written out
            }
        }
        public void SetPlayerData()
        { }
#if UNITY_EDITOR
        public bool doSave = false;
        private void Update()
        {
            if (doSave)
            {
                bool saveSuccess = SavePlayerData();
                if (saveSuccess)
                {
                    Debug.Log("Player data saved successfully.");
                }
                doSave = false;
            }
        }
#endif
    }
    public static class SaveSystem
    {
        public static string FilePath => Application.persistentDataPath + "/playerdata.json";
    }
}