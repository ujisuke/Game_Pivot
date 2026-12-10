using System.Collections;
using Common.Controller;
using UnityEngine;

namespace Common.View
{
    public class MyObjectView : MonoBehaviour
    {
        [SerializeField] private Animator animator;
        private MyObjectController mC;

        public void Initialize(MyObjectController mC, float delay)
        {
            this.mC = mC;
            StartCoroutine(InitializeCoroutine(delay));
        }

        private IEnumerator InitializeCoroutine(float delay)
        {
            yield return new WaitForSeconds(delay);
            mC.InitializedAction.Invoke();
        }

        public void DestroyObject(float delay)
        {
            StartCoroutine(DestroyCoroutine(delay));
        }

        private IEnumerator DestroyCoroutine(float delay)
        {
            PlayAnimation("Destroyed", delay);
            yield return new WaitForSeconds(delay);
            Destroy(gameObject);
        }

        public void PlayAnimation(string clipName, float playTime = -1f)
        {
            animator.speed = playTime > 0f ? 1f / playTime : 1f;
            animator.Play(clipName);
        }
    }
}