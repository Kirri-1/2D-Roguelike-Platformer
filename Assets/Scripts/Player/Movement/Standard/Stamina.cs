using Newtonsoft.Json;
using UnityEngine;

//TO DO: Make sure the default max stamina is set whenever I decide what the default is, after handling what stuff uses stamina to determine how much stamina is needed to pass the level. For now, it's set to 100, but that might change.
namespace Player.Movement.Structs
{
    [System.Serializable]
    public struct StaminaData
    {
        [System.Flags]
        public enum PlayerState
        {
            NotOnWall = 0,
            Climbing = 1 << 0,
            WallJump = 1 << 1,
        }
        public MovementStruct staminaStruct;
        [JsonProperty("Stamina state")]
        private PlayerState state;
        [JsonIgnore]
        public PlayerState State => state; 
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

        public void SetPlayerState(PlayerState newState)
        {
            state = newState;
        }

        public bool HasStamina() => staminaStruct.CurrentCharge < TotalStamina();

        public void SetDefaults()
        {
            state = PlayerState.NotOnWall;
            staminaStruct.SetDefaults(100, true);
        }
    }
}
