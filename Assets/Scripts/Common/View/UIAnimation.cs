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

        private void Awake()
        {
            originalScale = image.rectTransform.localScale;
        }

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

        public void PlayAnimation(string animationName, float time = -1f)
        {
            dummyAnimator.speed = time < 0f ? 1f : 1f / time;
            dummyAnimator.Play(animationName);
            image.sprite = dummy.sprite;
        }

        public void ScaleUp()
        {
            image.rectTransform.localScale *= 1.1f;
        }

        public void ScaleDown()
        {
            image.rectTransform.localScale = originalScale;
        }
    }
}