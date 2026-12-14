using UnityEngine;
using UnityEngine.UI;

namespace Common.View
{
    public class UIAnimation : MonoBehaviour
    {
        [SerializeField] private Image image;
        [SerializeField] private SpriteRenderer dummy;
        [SerializeField] private Animator dummyAnimator;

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
        
    }
}