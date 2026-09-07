using DebugHelper.DebugListManagerN;
using Environment.Data;
using Player.Movement.Structs;
using ProjectSystems.SaveSystems;
using UnityEngine;

namespace Player.Data
{
    [System.Serializable]
    public class PlayerData : MonoBehaviour, IVersionedSaveData
    {
        public const int CurrentSaveVersion = 1;
        private const string SaveFileName = "playerdata.json";

        [Header("Save Meta")]
        public int saveVersion = CurrentSaveVersion;
        public int SaveVersion { get => saveVersion; set => saveVersion = value; }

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
#if UNITY_EDITOR
        [SerializeField]
        bool resetSaveToDefaults = false;
#endif

        #region Reset Charges
        public void ResetAllCharges(EnvironmentData environmentdata = null, EnvironmentData.RechargeableAbilitiesEnum? rechargeableAbilities = EnvironmentData.RechargeableAbilitiesEnum.All)
        {
            if (environmentdata == null)
            {
                blinkData.blinkStruct.ResetCharges();
                dashData.dashStruct.ResetCharges();
                gravityData.gravityStruct.ResetCharges();
                jumpData.jumpStruct.ResetCharges();
                staminaData.staminaStruct.ResetCharges();
                DebugListManager.Instance.SendDebugMessage(new DebugMessageStruct
                {
                    message = "Environment Object was null during charge reset.",
                    category = DebugListManager.DebugCategory.Error,
                    channelName = "Default",
                    sourceComponent = this
                });
                return;
            }

            if (rechargeableAbilities == EnvironmentData.RechargeableAbilitiesEnum.All)
            {
                blinkData.blinkStruct.ResetCharges();
                dashData.dashStruct.ResetCharges();
                gravityData.gravityStruct.ResetCharges();
                jumpData.jumpStruct.ResetCharges();
                staminaData.staminaStruct.ResetCharges();
                DebugListManager.Instance.SendDebugMessage(new DebugMessageStruct
                {
                    message = "Allowed abilities = EnviromentData.RechargeableAbilitiesEnum.All",
                    category = DebugListManager.DebugCategory.Info,
                    channelName = "Default",
                    sourceComponent = this
                });
                return;
            }

            DebugListManager.Instance.SendDebugMessage(new DebugMessageStruct
            {
                message = "Allowed abilities != EnvironmentData.RechargeableAbilitiesEnum.All, but was mixed through the other available enums",
                category = DebugListManager.DebugCategory.Info,
                channelName = "Default",
                sourceComponent = this
            });

            if (environmentdata.HasFlags(EnvironmentData.RechargeableAbilitiesEnum.Jump))
                jumpData.jumpStruct.ResetCharges();

            if (environmentdata.HasFlags(EnvironmentData.RechargeableAbilitiesEnum.Dash))
                dashData.dashStruct.ResetCharges();

            if (environmentdata.HasFlags(EnvironmentData.RechargeableAbilitiesEnum.Blink))
                blinkData.blinkStruct.ResetCharges();

            if (environmentdata.HasFlags(EnvironmentData.RechargeableAbilitiesEnum.Stamina))
                staminaData.staminaStruct.ResetCharges();

            if (environmentdata.HasFlags(EnvironmentData.RechargeableAbilitiesEnum.Gravity))
                gravityData.gravityStruct.ResetCharges();
        }
        #endregion

        #region Recover Ability Charge
        public void RecoverAllCharges(int amount, EnvironmentData environmentdata, EnvironmentData.RechargeableAbilitiesEnum? allowedAbilities = EnvironmentData.RechargeableAbilitiesEnum.All)
        {
            if (allowedAbilities == EnvironmentData.RechargeableAbilitiesEnum.All)
            {
                blinkData.blinkStruct.RecoverCharge(amount);
                dashData.dashStruct.RecoverCharge(amount);
                gravityData.gravityStruct.RecoverCharge(amount);
                jumpData.jumpStruct.RecoverCharge(amount);
                staminaData.staminaStruct.RecoverCharge(amount);
                return;
            }

            if (environmentdata.HasFlags(EnvironmentData.RechargeableAbilitiesEnum.Jump))
                jumpData.jumpStruct.RecoverCharge(amount);

            if (environmentdata.HasFlags(EnvironmentData.RechargeableAbilitiesEnum.Dash))
                dashData.dashStruct.RecoverCharge(amount);

            if (environmentdata.HasFlags(EnvironmentData.RechargeableAbilitiesEnum.Blink))
                blinkData.blinkStruct.RecoverCharge(amount);

            if (environmentdata.HasFlags(EnvironmentData.RechargeableAbilitiesEnum.Stamina))
                staminaData.staminaStruct.RecoverCharge(amount);

            if (environmentdata.HasFlags(EnvironmentData.RechargeableAbilitiesEnum.Gravity))
                gravityData.gravityStruct.RecoverCharge(amount);
        }
        #endregion

        #region Consume Ability Charge
        public void ConsumeAbilityCharge(int amount, EnvironmentData environmentdata, EnvironmentData.RechargeableAbilitiesEnum? allowedAbilities = EnvironmentData.RechargeableAbilitiesEnum.All)
        {
            if (allowedAbilities == EnvironmentData.RechargeableAbilitiesEnum.All)
            {
                blinkData.blinkStruct.ConsumeCharge(amount);
                dashData.dashStruct.ConsumeCharge(amount);
                gravityData.gravityStruct.ConsumeCharge(amount);
                jumpData.jumpStruct.ConsumeCharge(amount);
                staminaData.staminaStruct.ConsumeCharge(amount);
                return;
            }

            if (environmentdata.HasFlags(EnvironmentData.RechargeableAbilitiesEnum.Jump))
                jumpData.jumpStruct.ConsumeCharge(amount);

            if (environmentdata.HasFlags(EnvironmentData.RechargeableAbilitiesEnum.Dash))
                dashData.dashStruct.ConsumeCharge(amount);

            if (environmentdata.HasFlags(EnvironmentData.RechargeableAbilitiesEnum.Blink))
                blinkData.blinkStruct.ConsumeCharge(amount);

            if (environmentdata.HasFlags(EnvironmentData.RechargeableAbilitiesEnum.Stamina))
                staminaData.staminaStruct.ConsumeCharge(amount);

            if (environmentdata.HasFlags(EnvironmentData.RechargeableAbilitiesEnum.Gravity))
                gravityData.gravityStruct.ConsumeCharge(amount);
        }
        #endregion

        private void Awake()
        {
            bool resetToDefault = false;
#if UNITY_EDITOR
            resetToDefault = resetSaveToDefaults;
#endif
            bool hasData = !resetToDefault && SaveSystem.Exists(SaveFileName);

            if (hasData)
                SaveSystem.PopulateFrom(SaveFileName, this);

            if (!hasData)
            {
                blinkData.SetDefaults();
                dashData.SetDefaults();
                gravityData.SetDefaults();
                jumpData.SetDefaults();
                movementData.SetDefaults();
                currencyData.SetDefaults();
                staminaData.SetDefaults();
                saveVersion = CurrentSaveVersion;
                bool saveSuccess = SaveSystem.Save(SaveFileName, this);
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
                SaveSystem.Save(SaveFileName, this);
        }

        private void MigrateSave()
        {
            saveVersion = CurrentSaveVersion;
            SaveSystem.Save(SaveFileName, this);
            Debug.Log($"Player data migrated to save version {CurrentSaveVersion}.");
        }

        public void SetPlayerData()
        { }

#if UNITY_EDITOR
        public bool doSave = false;
        private void Update()
        {
            if (doSave)
            {
                bool saveSuccess = SaveSystem.Save(SaveFileName, this);
                if (saveSuccess)
                {
                    Debug.Log("Player data saved successfully.");
                }
                doSave = false;
            }
        }
#endif
    }
}