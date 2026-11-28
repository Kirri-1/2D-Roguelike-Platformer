using DebugHelper.DebugListManagerN;
using Player.Data;
using System.Collections.Generic;
using UnityEditor.VersionControl;
using UnityEngine;

namespace Environment.WindN
{
    [RequireComponent(typeof(Collider2D))]
    public class WindComponent : MonoBehaviour   //TODO: Figure out how to use Vector2 to make the player go weaker/stronger depending on what way the wind is blowing. Too tired for that right now, but I can't sleep so I got this far.
        //Make a wind component tag for the wind trigger, this Component is on the player
    {

        private Collider2D windCollider;

        private HashSet<PlayerData> playerDataSet = new();

        private WindTag currentWind;

        private Vector2 calculatedWindSpeed;
        public Vector2 CalculatedWindSpeed => calculatedWindSpeed;

        private void Awake()
        {
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (!collision.TryGetComponent(out WindTag windTag))
                return;
            currentWind = windTag;
            DebugListManager.Instance.SendDebugMessage(new DebugMessageStruct
            {
                message = $"Current game object name: {currentWind.gameObject.name}",
                category = DebugListManager.DebugCategory.Info,
                channelName = "Default",
                sourceComponent = this,
                gameObject = currentWind.gameObject
            });
        }

        private void OnTriggerStay2D(Collider2D collision)
        {
            if (currentWind == null)
                return;

            calculatedWindSpeed = GetWindDirection();
        }

        private void OnTriggerExit2D(Collider2D collision)
        {
            if (!collision.TryGetComponent(out WindTag windTag))
                return;

            if (currentWind == windTag)
            {
                calculatedWindSpeed = new Vector2(0, 0);
                currentWind = null;
            }
        }

        Vector2 GetWindDirection()
        {
            if(currentWind == null)
                return Vector2.zero;
            Vector2 getWindDirection = Vector2.zero;
            switch (currentWind.WindDirection)
            {
                case WindTag.WindDirectionEnum.Left:
                    getWindDirection =  new Vector2(currentWind.WindSpeed * -1f, 0f);
                    break;

                case WindTag.WindDirectionEnum.Right:
                    getWindDirection = new Vector2(currentWind.WindSpeed * 1f, 0f);
                    break;

                case WindTag.WindDirectionEnum.Up:
                    getWindDirection = new Vector2(0f, currentWind.WindSpeed * 1f);
                    break;

                case WindTag.WindDirectionEnum.Down:
                    getWindDirection = new Vector2(0f, currentWind.WindSpeed * -1f);
                    break;

                default:
                    getWindDirection = Vector2.zero;
                    break;
            }

            string x = getWindDirection.x.ToString();
            string y = getWindDirection.y.ToString();
            DebugListManager.Instance.SendDebugMessage(new DebugMessageStruct
            {
                message = $"Get wind direction: x = {x}, y = {y}",
                category = DebugListManager.DebugCategory.Info,
                channelName = "Default",
                sourceComponent = this,
                gameObject = gameObject
            });
            return getWindDirection;
        }
    }
}