using UnityEngine;
using UnityEngine.UI;

namespace Common.View
{
    public class UIAnimation : MonoBehaviour
    {
        [SerializeField] private Image image;
        [SerializeField] private SpriteRenderer dummy;
        [SerializeField] private Animator dummyAnimator;
        Vector2 originalScale;

        private void Update()
        {
            if(dummy.enabled)
            {
                image.enabled = true;
                image.sprite = dummy.sprite;
            }
            else
                image.enabled = false;
        }

        public void PlayAnimation(string animationName)
        {
            dummyAnimator.Play(animationName);
        }

        public void ScaleUp()
        {
            originalScale = image.rectTransform.localScale;
            image.rectTransform.localScale *= 1.1f;
        }

        public void ScaleDown()
        {
            image.rectTransform.localScale = originalScale;
        }
    }
}