using System;
using UnityEngine;

namespace Sprites.Switcher
{
    [RequireComponent(typeof(SpriteRenderer))]
    public class SpriteSwitcher : MonoBehaviour //should allow for any object to switch to whatever provided sprite
                                                                    //made it an action cause I thought it would be better
    {
        SpriteRenderer spriteRenderer;

        private Action<Sprite> switchSprite;
        [SerializeField]
        private Sprite defaultSprite;
        public Sprite DefaultSprite => defaultSprite;

        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            if(defaultSprite == null)
                defaultSprite = spriteRenderer.sprite;
        }

        public void CallSpriteSwitch(Sprite spriteToSwitch = null)
        {
            if(spriteToSwitch == null)
                spriteToSwitch = defaultSprite;
            switchSprite?.Invoke(spriteToSwitch);
        }

        public void SwitchSprite(Sprite sprite)
        {
            spriteRenderer.sprite = sprite;
            Debug.Log($"Sprite was changed for gameobject: {gameObject.name}");
        }

        private void OnEnable()
        {
            switchSprite += SwitchSprite;
        }

        private void OnDisable()
        {
            switchSprite -= SwitchSprite;
        }
    }
}
