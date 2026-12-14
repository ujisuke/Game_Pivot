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
            image.sprite = dummy.sprite;
        }

        public void PlayAnimation(string animationName)
        {
            dummyAnimator.Play(animationName);
        }
        
    }
}