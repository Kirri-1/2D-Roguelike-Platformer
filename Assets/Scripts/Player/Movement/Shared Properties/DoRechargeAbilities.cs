using Player.Movement.Core;
using System.Collections;
using UnityEngine;
using Environment.Floors;
using DebugHelper.DebugListManagerN;

public class DoRechargeAbilities : AbstractPlayerAbilities
{
    private Coroutine activeRechargeRoutine;
    private Floor activeRoutineFloor;
    private Floor.FloorRechargeType? activeRoutineType;


    private void Update()
    {
        EvaluateFloorRecharge();
    }

    void EvaluateFloorRecharge()
    {
        var (floor, rechargeType, rechargeableAbilities) = groundCheck.TryGetFloorAndType();

        if (floor == null)
        {
            StopActiveRoutine();
            DebugListManager.Instance.SendDebugMessage(new DebugMessageStruct
            {
                message = "Floor was null!",
                category = DebugListManager.DebugCategory.Error,
                channelName = "Recharge Abilities",
                sourceComponent = this
            });
            return;
        }

        var floorRechargeType = rechargeType ?? Floor.FloorRechargeType.Normal;
        var rechargeAbilities = rechargeableAbilities ?? Floor.RechargeableAbilitiesEnum.All;

        if (rechargeAbilities == Floor.RechargeableAbilitiesEnum.None)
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

        if (floorRechargeType == Floor.FloorRechargeType.None)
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

        switch (floorRechargeType)
        {
            case Floor.FloorRechargeType.Normal:
                StopActiveRoutine();
                playerData.ResetAllCharges(floor);
                break;

            case Floor.FloorRechargeType.Recharge:
            case Floor.FloorRechargeType.Drain:
                if (activeRoutineFloor != floor || activeRoutineType != floorRechargeType)
                {
                    StopActiveRoutine();
                    activeRoutineFloor = floor;
                    activeRoutineType = floorRechargeType;
                    activeRechargeRoutine = StartCoroutine(RechargeOverTime(floor, floorRechargeType, rechargeAbilities));
                }
                break;

            case Floor.FloorRechargeType.None:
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
        activeRoutineFloor = null;
        activeRoutineType = null;
    }

    private IEnumerator RechargeOverTime(Floor floor, Floor.FloorRechargeType type, Floor.RechargeableAbilitiesEnum rechargeableAbilities)
    {
        bool recovering = type == Floor.FloorRechargeType.Recharge;
        float interval = 1f / floor.FloorRechargeRate;

        while (IsStillValid(floor, type, rechargeableAbilities))
        {
            yield return new WaitForSeconds(interval);

            if (!IsStillValid(floor, type, rechargeableAbilities))
                yield break;

            int amount = floor.FloorRechargeAmount;

            if (recovering)
            {
                playerData.RecoverAllCharges(amount, floor, rechargeableAbilities);
            }
            else
            {
                playerData.ConsumeAbilityCharge(amount, floor, rechargeableAbilities);
            }
        }
    }

    private bool IsStillValid(Floor floor, Floor.FloorRechargeType type, Floor.RechargeableAbilitiesEnum rechargeableAbilities)
    {
        bool isValid = false;
        var (currentFloor, currentType, currentRechargeableAbilities) = groundCheck.TryGetFloorAndType();
        var currentRechargeAbilities = currentRechargeableAbilities ?? Floor.RechargeableAbilitiesEnum.All;
        var currentRechargeType = currentType ?? Floor.FloorRechargeType.Normal;
        isValid =  currentFloor == floor && currentRechargeType == type && currentRechargeAbilities == rechargeableAbilities;
        return isValid;
    }
}