using System.Collections;
using System.Collections.Generic;
using Common.View;
using Save.Controller;
using Stage.Model;
using UnityEngine;
using UnityEngine.UI;

namespace Stage.View
{
    public class StageView : MonoBehaviour
    {
        [SerializeField] private Animator faceAnimator;
        private int oldR = 0;
        [SerializeField] private Animator tryAnimator;
        [SerializeField] private Animator ghost;
        [SerializeField] private List<GameObject> buttonList;
        [SerializeField] private UIAnimation result;
        [SerializeField] private Image mask;
        [SerializeField] private Image nextButton;
        [SerializeField] private Number shotNumber;
        [SerializeField] private Number timeNumber;
        [SerializeField] private Number imageShotNumber;
        [SerializeField] private Number imageTargetShotNumber;
        [SerializeField] private Number imageTimeNumber;
        [SerializeField] private Number imageTargetTimeNumber;
        [SerializeField] private Canvas resultCanvas;
        [SerializeField] private Animator side;
        private float sideTime = 0f;
        [SerializeField] private float sideDuration = 6f;

        public void Initialize()
        {
            if(SaveSystem.Instance != null)
            {
                if(SaveSystem.Instance.GetString("Localize") == "JP")    
                    PlayAnimation(tryAnimator, "TryJP");
                else
                    PlayAnimation(tryAnimator, "TryEN");
            }
            ghost.gameObject.SetActive(false);
            mask.gameObject.SetActive(false);
            resultCanvas.gameObject.SetActive(false);
            InitializeSide();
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
            ghost.gameObject.SetActive(true);
            tryAnimator.gameObject.SetActive(true);
            for(int i = 0; i < buttonList.Count; i++)
                buttonList[i].SetActive(false);
            if(SaveSystem.Instance.GetString("Localize") == "JP")    
                PlayAnimation(tryAnimator, "RetryJP");
            else
                PlayAnimation(tryAnimator, "RetryEN");
        }

        public void ShowResult()
        {
            StartCoroutine(ResultCoroutine());
        }

        private IEnumerator ResultCoroutine()
        {            
            mask.gameObject.SetActive(true);
            for(int i = 0; i < buttonList.Count; i++)
                buttonList[i].SetActive(false);
            yield return new WaitForSeconds(0.1f);
            resultCanvas.gameObject.SetActive(true);
            result.PlayAnimation(StageModel.Instance.EvaluateScore());
            imageShotNumber.Set(StageModel.Instance.Shot);
            imageTargetShotNumber.Set(StageModel.Instance.TargetShot);
            imageTimeNumber.Set(StageModel.Instance.Time);
            imageTargetTimeNumber.Set(StageModel.Instance.TargetTime);
        }

        public void SetData()
        {
            shotNumber.Set(StageModel.Instance.Shot);
            timeNumber.Set(StageModel.Instance.Time);
        }

        public void InitializeSide()
        {
            sideTime = (int)Random.Range(0,9) * sideDuration;
            UpdateSide();
        }

        public void UpdateSide()
        {
            sideTime += Time.deltaTime;
            if(sideTime > sideDuration * 9f)
                sideTime = 0f;
            side.Play(((int)(sideTime / sideDuration)).ToString());
        }
    }
}