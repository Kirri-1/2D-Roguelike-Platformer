using DebugHelper.DebugListManagerN;
using Environment.Data;
using Player.HurtBox;
using Player.Movement.Core;
using System.Collections;
using UnityEngine;


namespace Player.RechargeAbilities
{
    public class DoRechargeAbilities : AbstractPlayerAbilities
    {
        private Coroutine activeRechargeRoutine;
        private EnvironmentData activeRoutineEnvironment;
        private EnvironmentData.EnvironmentRechargeType? activeRoutineType;

        protected override void Awake()
        {
            base.Awake();
        }

        private void Update()
        {
            //EvaluateEnvironmentRecharge();
        }

        private void FixedUpdate()
        {
            //EvaluateEnvironmentRecharge();
        }
        private void OnTriggerStay2D(Collider2D collision)
        {
            EvaluateEnvironmentRecharge();
        }

        private void OnCollisionStay2D(Collision2D collision)
        {
            EvaluateEnvironmentRecharge();
        }

        void EvaluateEnvironmentRecharge()
        {
            DebugListManager.Instance.SendDebugMessage(new DebugMessageStruct
            {
                message = "EvaluateEnvironmentRecharge started",
                category = DebugListManager.DebugCategory.Info,
                channelName = "Recharge Abilities",
                sourceComponent = this,
                gameObject = null
            });
            var (environmentdata, rechargeType, rechargeableAbilities) = groundCheck.TryGetEnvironmentAndType();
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
                    playerData.ResetAllCharges(environmentdata); //there's a bug here that sometimes allows using an ability when going from the ground without consuming a charge. I'm not sure why
                    break;                                                       //despite me trying to rework it, it's STILL happening. I once tried a Coroutine for this, which worked, but meant things weren't as instant as I wanted them to be
                                                                                 //however, with the current method, it's no longer "sometimes it won't consume", it's now "every time, on the first time"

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

                if (recovering) //have it use the rechargeAbilities I get from EnvironmentData, so that I can have it recharge only certain abilities, or all of them, depending on the environment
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
}