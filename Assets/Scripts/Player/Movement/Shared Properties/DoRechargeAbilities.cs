using DebugHelper.DebugListManagerN;
using Environment.Data;
using Player.Movement.Core;
using System.Collections;
using UnityEngine;

public class DoRechargeAbilities : AbstractPlayerAbilities
{
    private Coroutine activeRechargeRoutine;
    private EnvironmentData activeRoutineEnvironment;
    private EnvironmentData.EnvironmentRechargeType? activeRoutineType;


    private void Update()
    {
        EvaluateEnvironmentRecharge();
    }

    void EvaluateEnvironmentRecharge()
    {
        var (environmentdata, rechargeType, rechargeableAbilities) = groundCheck.TryGetEnvironmentAndType();
        Debug.Log($"env={(environmentdata ? environmentdata.name : "null")}, type={rechargeType}, abilities={rechargeableAbilities}");
        if (environmentdata == null)
        {
            StopActiveRoutine();
            DebugListManager.Instance.SendDebugMessage(new DebugMessageStruct
            {
                message = "EnvironmentObject was null!",
                category = DebugListManager.DebugCategory.Error,
                channelName = "Recharge Abilities",
                sourceComponent = this
            });
            return;
        }
        var environmentRechargeType = rechargeType ?? EnvironmentData.EnvironmentRechargeType.Normal;
        var rechargeAbilities = rechargeableAbilities ?? EnvironmentData.RechargeableAbilitiesEnum.All;

        if (rechargeAbilities == EnvironmentData.RechargeableAbilitiesEnum.None)
        {
            DebugListManager.Instance.SendDebugMessage(new DebugMessageStruct
            {
                message = "Ability charge type either has no value, or was set to none!",
                category = DebugListManager.DebugCategory.Warning,
                channelName = "Recharge Abilities",
                sourceComponent = this
            });
            return;
        }

        if (environmentRechargeType == EnvironmentData.EnvironmentRechargeType.None)
        {
            DebugListManager.Instance.SendDebugMessage(new DebugMessageStruct
            {
                message = "Recharge type either has no value, or was set to none!",
                category = DebugListManager.DebugCategory.Warning,
                channelName = "Recharge Abilities",
                sourceComponent = this
            });
            return;
        }

        switch (environmentRechargeType)
        {
            case EnvironmentData.EnvironmentRechargeType.Normal:
                StopActiveRoutine();
                playerData.ResetAllCharges(environmentdata);
                break;

            case EnvironmentData.EnvironmentRechargeType.Recharge:
            case EnvironmentData.EnvironmentRechargeType.Drain:
                if (activeRoutineEnvironment != environmentdata || activeRoutineType != environmentRechargeType)
                {
                    StopActiveRoutine();
                    activeRoutineEnvironment = environmentdata;
                    activeRoutineType = environmentRechargeType;
                    activeRechargeRoutine = StartCoroutine(RechargeOverTime(environmentdata, environmentRechargeType, rechargeAbilities));
                }
                break;

            case EnvironmentData.EnvironmentRechargeType.None:
            default:
                StopActiveRoutine();
                break;
        }

    }

    private void OnDisable()
    {
        StopActiveRoutine();
    }

    private void StopActiveRoutine()
    {
        if (activeRechargeRoutine != null)
            StopCoroutine(activeRechargeRoutine);

        activeRechargeRoutine = null;
        activeRoutineEnvironment = null;
        activeRoutineType = null;
    }

    private IEnumerator RechargeOverTime(EnvironmentData environmentdata, EnvironmentData.EnvironmentRechargeType type, EnvironmentData.RechargeableAbilitiesEnum rechargeableAbilities)
    {
        bool recovering = type == EnvironmentData.EnvironmentRechargeType.Recharge;
        float interval = 1f / environmentdata.EnvironmentRechargeRate;

        while (IsStillValid(environmentdata, type, rechargeableAbilities))
        {
            yield return new WaitForSeconds(interval);

            if (!IsStillValid(environmentdata, type, rechargeableAbilities))
                yield break;

            int amount = environmentdata.EnvironmentRechargeAmount;

            if (recovering)
            {
                playerData.RecoverAllCharges(amount, environmentdata, rechargeableAbilities);
            }
            else
            {
                playerData.ConsumeAbilityCharge(amount, environmentdata, rechargeableAbilities);
            }
        }
    }

    private bool IsStillValid(EnvironmentData environmentdata, EnvironmentData.EnvironmentRechargeType type, EnvironmentData.RechargeableAbilitiesEnum rechargeableAbilities)
    {
        bool isValid = false;
        var (currentEnvironmentObject, currentType, currentRechargeableAbilities) = groundCheck.TryGetEnvironmentAndType();
        var currentRechargeAbilities = currentRechargeableAbilities ?? EnvironmentData.RechargeableAbilitiesEnum.All;
        var currentRechargeType = currentType ?? EnvironmentData.EnvironmentRechargeType.Normal;
        isValid = currentEnvironmentObject == environmentdata && currentRechargeType == type && currentRechargeAbilities == rechargeableAbilities;
        return isValid;
    }
}