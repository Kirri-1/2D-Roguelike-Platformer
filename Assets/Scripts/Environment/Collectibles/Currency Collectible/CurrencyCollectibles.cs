using UnityEngine;
using Player.Data;
using DebugN;
using ProjectSystems.MathEnums;

namespace Environment.Collectibles.CurrencyCollectible
{
    [RequireComponent(typeof(Collider2D))]
    public class CurrencyCollectibles : MonoBehaviour
    {
        Collider2D col;
        [SerializeField]
        [Tooltip("Amount of currency the player will get upon collection")]
        private int currencyValue = 1;

        [SerializeField]
        private MathEnums.MathOperation mathOperation = MathEnums.MathOperation.Add;
        private MathEnums.MathOperation validOperations = MathEnums.MathOperation.Add | MathEnums.MathOperation.Percentage | MathEnums.MathOperation.Subtract;

        [SerializeField]
        private bool isTrigger = true;
        private void Awake()
        {
            col = GetComponent<Collider2D>();
            if(isTrigger)
                col.isTrigger = true;
        }

        private void OnTriggerEnter2D(Collider2D collider)
        {
            if (!isTrigger)
                return;

            if (!collider.TryGetComponent(out PlayerCurrency playerCurrency))
                return;
            AddCurrency(playerCurrency, mathOperation);
        }

        void OnCollisionEnter2D(Collision2D collision)
        {
            if (isTrigger)
                return;
            if (!collision.gameObject.TryGetComponent(out PlayerCurrency playerCurrency))
                return;
            AddCurrency(playerCurrency, mathOperation);
        }

        void AddCurrency(PlayerCurrency playerCurrency, MathEnums.MathOperation operation = MathEnums.MathOperation.Add)
        {
            playerCurrency.AddCurrency(currencyValue, operation);
            if(DebugMode.DebugModeActive)
                Debug.Log($"Player earned {currencyValue} currency");
            gameObject.SetActive(false);
        }

        private void OnValidate()
        {
            if (!validOperations.HasFlag(mathOperation))
            {
                Debug.Log($"Math Operation is invalid for this item! Make sure it's: \nAdd, \nMultiply, \nPercentage"); //figure out why this isn't working?
            }
        }
    }
}
