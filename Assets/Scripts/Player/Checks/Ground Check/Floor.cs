using UnityEngine;
using DebugHelper.DebugListManagerN;

namespace Environment.Floors
{
    [RequireComponent(typeof(Collider2D))]
    public class Floor : MonoBehaviour
    {
        //TODO: Change materials into particles, or however it's decided to tell what type of platforms there. Material code should be changed to that code.
        //Not keeping material due to conflicts with art design in the levels for the future.

        //TODO: Decide if FloorCollisionType should stay or not. If so, decide what to do with them, and how they should interact with the player

        //[SerializeField]
        //[Tooltip("The material to use when the floor has no recharge")]
        //Material noRechargeMaterial;
        //[SerializeField]
        //[Tooltip("The material to use when the floor has normal recharge")]
        //Material normalRechargeMaterial;
        //[SerializeField]
        //[Tooltip("The material to use when the floor has recharge over time")]
        //Material rechargeMaterial;
        //[SerializeField]
        //[Tooltip("The material to use when the floor drains charge over time")]
        //Material drainMaterial;
        public enum FloorCollisionType
        {
            Normal,
            Slippery,
            Sticky
        }
        [SerializeField]
        [Tooltip("The type of collision this floor has. Normal means normal friction")]
        private FloorCollisionType collisionType = FloorCollisionType.Normal;
        public FloorCollisionType CollisionType => collisionType;

        public enum FloorRechargeType
        {
            None,
            Normal,
            Recharge,
            Drain //potentially won't be used
        }
        [SerializeField]
        [Tooltip("The type of recharge this floor provides. Normal means instant recharge")]
        private FloorRechargeType rechargeType = FloorRechargeType.Normal;
        public FloorRechargeType RechargeType => rechargeType;

        [SerializeField]
        [Tooltip("The rate at which this floor recharges abilities. Only used if RechargeType is Recharge or Drain")]
        private int rechargeRate = 1;
        public int FloorRechargeRate => rechargeRate > 0 ? rechargeRate : 1;

        [SerializeField]
        [Tooltip("The amount of charge this floor provides. Only used if RechargeType is Recharge or Drain")]
        private int rechargeAmount = 1;
        public int FloorRechargeAmount => rechargeAmount > 0 ? rechargeAmount : 1;

        [System.Flags]
        public enum RechargeableAbilitiesEnum
        {
            None = 0,
            Jump = 1 << 0,
            Dash = 1 << 1,
            Blink = 1 << 2,
            Stamina = 1 << 3,
            Gravity = 1 << 4,
            All = Jump | Dash | Blink | Stamina | Gravity,
        }
        [SerializeField]
        [Tooltip("The abilities, if any, that will be recharged. Do not use \"Everything\", only use All to select all abilities")]
        private RechargeableAbilitiesEnum rechargeableAbilities = RechargeableAbilitiesEnum.All;
        public RechargeableAbilitiesEnum RechargeableAbilities => rechargeableAbilities;


        //void UpdateMaterial()
        //{
        //    var renderer = GetComponent<Renderer>();
        //    if (renderer == null)
        //    {
        //        DebugListManager.Instance.SendDebugMessage(new DebugMessageStruct
        //        {
        //            message = "Renderer is null for floor: " + gameObject.name,
        //            sourceComponent = this,
        //            category = DebugListManager.DebugCategory.Assert,
        //            channelName = "Floor"
        //        });
        //        return;
        //    }

        //    Material material = null;

        //    switch (rechargeType)
        //    {
        //        case FloorRechargeType.None:
        //            material = GetMaterial(noRechargeMaterial);
        //            break;
        //        case FloorRechargeType.Normal:
        //            material = GetMaterial(normalRechargeMaterial);
        //            break;
        //        case FloorRechargeType.Recharge:
        //            material = GetMaterial(rechargeMaterial);
        //            break;
        //        case FloorRechargeType.Drain:
        //            material = GetMaterial(drainMaterial);
        //            break;
        //    }
        //    if (material == null)
        //        return;
        //    renderer.material = material;
        //}

        Material GetMaterial(Material material)
        {
            if (material == null)
            {
                if (DebugListManager.Instance == null)
                {
                    Debug.LogError("DebugListManager is null. Cannot send debug message for floor: " + gameObject.name);
                    return null;
                }
                DebugListManager.Instance.SendDebugMessage(new DebugMessageStruct
                {
                    message = "Material is null for floor: " + gameObject.name,
                    sourceComponent = this,
                    category = DebugListManager.DebugCategory.Assert,
                    channelName = "Floor"
                });
                return null;
            }
            return material;
        }

        void NormalizeRechargeableAbilities()
        {
            if (rechargeableAbilities.HasFlag(RechargeableAbilitiesEnum.All) && rechargeableAbilities != RechargeableAbilitiesEnum.All)
            {
                rechargeableAbilities = RechargeableAbilitiesEnum.All;
                DebugListManager.Instance.SendDebugMessage(new DebugMessageStruct
                {
                    message = "All cannot be combined with other ability flags. Reset to All only.",
                    sourceComponent = this,
                    category = DebugListManager.DebugCategory.Warning,
                    channelName = "Floor"
                });
            }
        }

        private void OnValidate()
        {
            NormalizeRechargeableAbilities();
            //UpdateMaterial();
        }

        public bool HasFlags(RechargeableAbilitiesEnum allowedAbilities)
        {
            return rechargeableAbilities.HasFlag(allowedAbilities);
        }
    }
}