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

        [System.Flags]
        public enum PlayerAbilities
        {
            None = 0,
            Blink = 1<< 0,
            Dash = 1 << 1,
            Jump = 1 << 2,
            Stamina = 1 << 3,
        }

        [Header("Movement Structs")]
        public BlinkData blinkData;
        public DashData dashData;
        public GravityData gravityData;
        public JumpData jumpData;
        public MovementData movementData;
        public StaminaData staminaData;
        //[Header("Currency Struct")]
        //public CurrencyData currencyData;
        [SerializeField]
        bool doSaveBool = true;
#if UNITY_EDITOR
        [SerializeField]
        bool resetSaveToDefaults = false;
#endif

        #region Reset Charges
        bool HasChargesAndIsntZero(MovementStruct abilityStruct)
        {
            return abilityStruct.HasCharges && abilityStruct.CurrentCharge != 0;
        }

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
                    channelName = "PlayerData",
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
                    channelName = "PlayerData",
                    sourceComponent = this
                });
                return;
            }

            DebugListManager.Instance.SendDebugMessage(new DebugMessageStruct
            {
                message = "Allowed abilities != EnvironmentData.RechargeableAbilitiesEnum.All, but was mixed through the other available enums",
                category = DebugListManager.DebugCategory.Info,
                channelName = "PlayerData",
                sourceComponent = this
            });

            if (HasChargesAndIsntZero(jumpData.jumpStruct) && environmentdata.HasFlags(EnvironmentData.RechargeableAbilitiesEnum.Jump))
                jumpData.jumpStruct.ResetCharges();

            if (HasChargesAndIsntZero(jumpData.jumpStruct) && environmentdata.HasFlags(EnvironmentData.RechargeableAbilitiesEnum.Dash))
                dashData.dashStruct.ResetCharges();

            if (HasChargesAndIsntZero(jumpData.jumpStruct) && environmentdata.HasFlags(EnvironmentData.RechargeableAbilitiesEnum.Blink))
                blinkData.blinkStruct.ResetCharges();

            if (HasChargesAndIsntZero(jumpData.jumpStruct) && environmentdata.HasFlags(EnvironmentData.RechargeableAbilitiesEnum.Stamina))
                staminaData.staminaStruct.ResetCharges();

            if (HasChargesAndIsntZero(jumpData.jumpStruct) && environmentdata.HasFlags(EnvironmentData.RechargeableAbilitiesEnum.Gravity))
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

            if (HasChargesAndIsntZero(jumpData.jumpStruct) && environmentdata.HasFlags(EnvironmentData.RechargeableAbilitiesEnum.Jump))
                jumpData.jumpStruct.RecoverCharge(amount);

            if (HasChargesAndIsntZero(dashData.dashStruct) && environmentdata.HasFlags(EnvironmentData.RechargeableAbilitiesEnum.Dash))
                dashData.dashStruct.RecoverCharge(amount);

            if (HasChargesAndIsntZero(blinkData.blinkStruct) && environmentdata.HasFlags(EnvironmentData.RechargeableAbilitiesEnum.Blink))
                blinkData.blinkStruct.RecoverCharge(amount);

            if (HasChargesAndIsntZero(staminaData.staminaStruct) && environmentdata.HasFlags(EnvironmentData.RechargeableAbilitiesEnum.Stamina))
                staminaData.staminaStruct.RecoverCharge(amount);

            if (HasChargesAndIsntZero(gravityData.gravityStruct) && environmentdata.HasFlags(EnvironmentData.RechargeableAbilitiesEnum.Gravity))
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


        #region Temp Ability Upgrades
        public void AddTempUpgrades(PlayerAbilities playerAbilities, int amount)
        {
            if(playerAbilities.HasFlag(PlayerAbilities.Jump))
            {
                jumpData.jumpStruct.IncreaseTempCharge(amount);
            }
            if(playerAbilities.HasFlag(PlayerAbilities.Dash))
            {
                dashData.dashStruct.IncreaseTempCharge(amount);
            }
            if(playerAbilities.HasFlag(PlayerAbilities.Blink))
            {
                blinkData.blinkStruct.IncreaseTempCharge(amount);
            }
            if(playerAbilities.HasFlag(PlayerAbilities.Stamina))
            {
                staminaData.staminaStruct.IncreaseTempCharge(amount);
            }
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
                //currencyData.SetDefaults();
                staminaData.SetDefaults();
                saveVersion = CurrentSaveVersion;
                bool saveSuccess = SaveSystem.Save(SaveFileName, this); //"this" is failing. however, after testing, "jumpData", "blinkData", and "dashData" do properly save on their own. "movementData" and "staminaData" don't, however
                //if (saveSuccess)
                //{
                //    DebugListManager.Instance.SendDebugMessage(new DebugMessageStruct
                //    {
                //        message = "Player data initialized and saved succesfully",
                //        category = DebugListManager.DebugCategory.Info,
                //        channelName = "PlayerData",
                //        sourceComponent = this
                //    });
                //}
            }
            else if (saveVersion < CurrentSaveVersion)
            {
                MigrateSave();
            }

            if (doSaveBool)
                SaveSystem.Save(SaveFileName, this); //"this" is failing. however, after testing, "jumpData", "blinkData", and "dashData" do properly save on their own. "movementData" and "staminaData" don't, however
        }

        private void MigrateSave()
        {
            saveVersion = CurrentSaveVersion;
            SaveSystem.Save(SaveFileName, this);
            //DebugListManager.Instance.SendDebugMessage(new DebugMessageStruct
            //{
            //     message = $"Player data migrated to save version {CurrentSaveVersion}",
            //     category = DebugListManager.DebugCategory.Info,
            //     channelName = "PlayerData",
            //     sourceComponent = this
            //});
        }

#if UNITY_EDITOR
        public bool doSave = false;
        private void Update()
        {
            if (doSave)
            {
                bool saveSuccess = SaveSystem.Save(SaveFileName, this);
                //if (saveSuccess)
                //{
                //    Debug.Log("Player data saved successfully.");
                //}
                doSave = false;
            }
        }
#endif
    }
}