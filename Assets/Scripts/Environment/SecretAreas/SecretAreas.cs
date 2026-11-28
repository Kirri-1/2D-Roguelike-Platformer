using UnityEngine;
using Player.Tags;
using System.Collections;
using DebugHelper.DebugListManagerN;

namespace SecretArea
{
    public class SecretAreas : MonoBehaviour //attempted a test of building my own tween. didn't get what I wanted, but I know I'm close, and without internet I can't search it up, nor search up how to use PeachyTween
    {
        SpriteRenderer spriteRenderer;

        Color defaultColor = new(Color.green.r, Color.green.g, Color.green.b, 255);
        float fadedAlpha = 0.25f;
        float fullAlpha = 1;
        [SerializeField]
        float duration = 1.0f;

        bool isTriggered = false;

        Coroutine tweenAlpha;
        

        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();

            spriteRenderer.color = defaultColor;
        }

        public void OnTriggerEnter2D(Collider2D collision)
        {
            if (isTriggered)
                return;
            if (tweenAlpha != null)
                return;
            if (!collision.TryGetComponent(out PlayerTag playerTag))
                return;
            isTriggered = true;
            tweenAlpha = StartCoroutine(TweenArea());

        }

        public void OnTriggerExit2D(Collider2D collision)
        {
            if (!isTriggered)
                return;
            if (!collision.TryGetComponent(out PlayerTag playerTag))
                return;

            if (tweenAlpha != null)
                StopCoroutine(tweenAlpha);
            tweenAlpha = null;
            spriteRenderer.color = defaultColor;
            isTriggered = false;
        }

        IEnumerator TweenArea()
        {
            DebugListManager.Instance.SendDebugMessage(new DebugMessageStruct
            {
                message = "TweenArea courotine started",
                category = DebugListManager.DebugCategory.Info,
                sourceComponent = this,
                channelName = "SecretAreas"
            });
            while (spriteRenderer.color.a != fadedAlpha && isTriggered)
            {
                yield return new WaitForSeconds(1f);

                float lerpAlpha = Mathf.Lerp(fullAlpha, fadedAlpha, duration);

                spriteRenderer.color = new Color(defaultColor.r, defaultColor.g, defaultColor.b, lerpAlpha);
                DebugListManager.Instance.SendDebugMessage(new DebugMessageStruct
                {
                    message = $"Calculated lerpAlpha: {lerpAlpha}",
                    category = DebugListManager.DebugCategory.Info,
                    sourceComponent = this,
                    channelName = "SecretAreas"
                });
            }
        }
    }
}
