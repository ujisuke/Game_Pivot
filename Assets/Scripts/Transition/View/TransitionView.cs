using System.Collections;
using Stage.Controller;
using Transition.Controller;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Transition.View
{
    public class TransitionView : MonoBehaviour
    {
        [SerializeField] private Animator animator;
        [SerializeField] private Canvas canvas;
        [SerializeField] private float inTime;
        [SerializeField] private float outTime;
        [HideInInspector] public string CurrentSceneName;
        [SerializeField] private Canvas maskCanvas;

        public void Initialize()
        {
            canvas.enabled = false;
            maskCanvas.enabled = false;
        }

        public void ChangeScene(string to, bool isInitial)
        {
            StartCoroutine(ChangeSceneCoroutine(to, isInitial));
        }

        private IEnumerator ChangeSceneCoroutine(string to, bool isInitial)
        {
            canvas.enabled = true;
            maskCanvas.enabled = true;
            PlayAnimation("In", inTime);
            yield return new WaitForSeconds(inTime);
            if(!isInitial)
                SceneManager.UnloadSceneAsync(CurrentSceneName);
            SceneManager.LoadSceneAsync(to, LoadSceneMode.Additive);
            CurrentSceneName = to;
            yield return new WaitForSeconds(0.1f);
            PlayAnimation("Out", outTime);
            yield return new WaitForSeconds(outTime);
            canvas.enabled = false;
            maskCanvas.enabled = false;
        }

        private void PlayAnimation(string name, float time)
        {
            animator.speed = 1f / time;
            animator.Play(name);
        }
    }
}