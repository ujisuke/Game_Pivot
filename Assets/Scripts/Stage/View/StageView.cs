using System.Collections;
using UnityEngine;

namespace Stage.View
{
    public class StageView : MonoBehaviour
    {
        [SerializeField] private Animator faceAnimator;
        private int oldR = 0;
        [SerializeField] private Animator tryAnimator;

        public void Initialize()
        {    
            PlayAnimation(tryAnimator, "Try");
        }

        public void UnsetTry()
        {
            tryAnimator.gameObject.SetActive(false);
        }

        public void PlayFaceAnimation(string playerState)
        {
            if(playerState == "Idle")
                StartCoroutine(PlayFaceAnimationCoroutine("Idle"));
            else if(playerState == "Rotate")
            {
                oldR = (oldR + 1) % 3;
                StartCoroutine(PlayFaceAnimationCoroutine("Rotate" + oldR));
            }
            else if(playerState == "Destroyed")
                PlayAnimation(faceAnimator, "Destroyed");
        }

        private IEnumerator PlayFaceAnimationCoroutine(string name)
        {
            PlayAnimation(faceAnimator, "Off");
            yield return new WaitForSeconds(0.2f);
            AnimatorClipInfo[] clipInfo = faceAnimator.GetCurrentAnimatorClipInfo(0);
            if(clipInfo[0].clip.name != "Destroyed")
                PlayAnimation(faceAnimator, name);
        }

        private void PlayAnimation(Animator animator, string name)
        {
            animator.Play(name);
        }

        public void SetRetry()
        {
            tryAnimator.gameObject.SetActive(true);
            PlayAnimation(tryAnimator, "Retry");
        }
    }
}