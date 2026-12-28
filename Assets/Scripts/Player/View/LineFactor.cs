using System.Collections;
using System.Collections.Generic;
using Player.Controller;
using Stage.Controller;
using UnityEngine;

namespace Player.View
{
    public class LineFactor : MonoBehaviour
    {
        [SerializeField] private float blinkDuration = 0.3f;
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private Animator animator;

        public void Initialize(int number, int count)
        {
            StartCoroutine(BlinkCoroutine(number, count));
            if(StageController.Instance != null && StageController.Instance.IsOnInvincible)
                animator.Play("InvincibleIdle");
        }

        private IEnumerator BlinkCoroutine(int number, int count)
        {
            int i = 0;
            while(true)
            {
                spriteRenderer.enabled = i != number;
                i = (i + 1) % count;  
                yield return new WaitForSeconds(blinkDuration);              
            }
        }
    }
}