using System.Collections;
using UnityEngine;

namespace Environment.Glitchy
{
    [RequireComponent(typeof(Collider2D))]
    [RequireComponent(typeof(SpriteRenderer))]
    public class GlitchyEnvironments : MonoBehaviour //Testing a future ability. Not something the player will be able to do, something the main antagonist will be able to do
    {
        Collider2D objectCollider;
        [SerializeField]
        [Tooltip("On start/level load, determines whether this object starts glitched or not")]
        bool startGlitched = false;

        SpriteRenderer spriteRenderer;

        bool isGlitched = false;
        public bool IsGlitched => isGlitched;
        [SerializeField]
        float timeBetweenGlitchOscillation = 4f;
        [SerializeField]
        [Tooltip("Debug Color for is glitched")]
        Color glitchColor = Color.grey;
        [SerializeField]
        [Tooltip("Debug Color for isn't glitched")]
        Color normalColor = Color.darkMagenta;

        Coroutine glitchCoroutine;

        private void Awake()
        {
            objectCollider = GetComponent<Collider2D>();
            spriteRenderer = GetComponent<SpriteRenderer>();
            if(startGlitched)
            {
                objectCollider.isTrigger = true;
                isGlitched = true;
                spriteRenderer.color = glitchColor;
            }
            else
            {
                objectCollider.isTrigger = false;
                isGlitched = false;
                spriteRenderer.color = normalColor;
            }
        }

        private void Start()
        {
            OscellateGlitch();
        }

        public void SetGlitched(bool _isGlitched)
        {
            objectCollider.isTrigger = _isGlitched;
            isGlitched = _isGlitched;
            if (_isGlitched)
                spriteRenderer.color = glitchColor;
            else
                spriteRenderer.color = normalColor;
        }

        public void OscellateGlitch()
        {
            if (glitchCoroutine != null)
                return;

            glitchCoroutine = StartCoroutine(OscellateGlitchCoroutine(timeBetweenGlitchOscillation));
        }

        public void StopOscellate()
        {
            if (glitchCoroutine == null)
                return;
            StopCoroutine(glitchCoroutine);
        }

        IEnumerator OscellateGlitchCoroutine(float timeBetween, bool _startGlitched = true)
        {
            bool startGlitched = _startGlitched;
            while (true)
            {
                yield return new WaitForSeconds(timeBetween);
                SetGlitched(startGlitched);
                startGlitched = !startGlitched;
            }
        }

        private void OnValidate()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();

            if (startGlitched)
            {
                spriteRenderer.color = glitchColor;
                isGlitched = true;
            }
            else
            {
                spriteRenderer.color = normalColor;
                isGlitched = false;
            }
        }
    }
}
