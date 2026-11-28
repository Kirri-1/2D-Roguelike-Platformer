using Player.Data;
using UnityEngine;

namespace Environment.Upgrades
{
    [RequireComponent(typeof(Collider2D))]
    public class TempUpgrades : MonoBehaviour  //I can now do flat upgrades! I may revision this later to also allow for percentage upgrades, although percent of what I'm not sure, and that's if I decide to do that (may be op if I do).
    {
        [SerializeField]
        PlayerData.PlayerAbilities upgradeAbilities;
        [SerializeField]
        int amount;

        Collider2D objectCollider;
        private void Awake()
        {
            objectCollider = GetComponent<Collider2D>();
            objectCollider.isTrigger = true;
        }
        private void OnTriggerEnter2D(Collider2D collision)
        {
            UpgradeTemps(collision);
        }


        void UpgradeTemps(Collider2D collision)
        {
            if (!collision.TryGetComponent(out PlayerData playerData))
                return;

            playerData.AddTempUpgrades(upgradeAbilities, amount);
            gameObject.SetActive(false);
        }
    }
}
