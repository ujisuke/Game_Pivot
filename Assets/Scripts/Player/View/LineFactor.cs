using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Player.View
{
    public class LineFactor : MonoBehaviour
    {
        [SerializeField] private float blinkDuration = 0.3f;
        [SerializeField] private SpriteRenderer spriteRenderer;

        public void Initialize(int number, int count)
        {
            StartCoroutine(BlinkCoroutine(number, count));
        }

        private IEnumerator BlinkCoroutine(int number, int count)
        {
            int i = 0;
            while(true)
            {
                spriteRenderer.color = i == number ? new Color(0f, 0f, 0f, 0f) : new Color(1f, 1f, 1f, 1f);
                i = (i + 1) % count;  
                yield return new WaitForSeconds(blinkDuration);              
            }
        }
    }
}