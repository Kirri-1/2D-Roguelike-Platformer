using Newtonsoft.Json;
using UnityEngine;
using ProjectSystems.MathEnums;

//TO DO: Make sure the default max stamina is set whenever I decide what the default is, after handling what stuff uses stamina to determine how much stamina is needed to pass the level. For now, it's set to 100, but that might change.
namespace Player.Movement.Structs
{
    [System.Serializable]
    public struct StaminaData
    {
        public MovementStruct staminaStruct;
        public StatBuffs staminaStatBuffs;

        public int TotalStamina(MathEnums.MathOperation modifier = MathEnums.MathOperation.Add)
        {
            float baseStamina = staminaStruct.MaxCharges;
            float combinedBuffAmount = staminaStatBuffs.TotalBuffs(baseStamina);
            float newStamina = baseStamina;
            switch (modifier)
            {
                case MathEnums.MathOperation.Add:
                    newStamina += combinedBuffAmount;
                    break;
                case MathEnums.MathOperation.Override:
                    newStamina = combinedBuffAmount;
                    break;
                default:
                    Debug.LogError("Unhandled MathOperation in TotalStamina");
                    break;
            }
            return Mathf.CeilToInt(newStamina);
        }

        public void ModifyStamina(int amount)
        {
            staminaStruct.SetCharge(amount);
        }

        public void RecoverStamina(int amount)
        {
            staminaStruct.RecoverCharge(amount);
        }

        public void ConsumeStamina(int amount)
        {
            staminaStruct.ConsumeCharge(amount);
        }

        public bool HasStamina() => staminaStruct.CurrentCharge < TotalStamina();

        public void SetDefaults()
        {
            staminaStruct.SetDefaults(100,  1000, true);
        }
    }
}
