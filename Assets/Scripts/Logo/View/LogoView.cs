using System.Collections;
using Common.View;
using Transition.Controller;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Logo.View
{
    public class LogoView : MonoBehaviour
    {
        [SerializeField] private Canvas canvas;

        public void Initialize()
        {
            StartCoroutine(LogoCoroutine());
        }

        private IEnumerator LogoCoroutine()
        {
            canvas.enabled = false;
            yield return new WaitForSeconds(1f);
            canvas.enabled = true;
            SingletonAudio.Instance.PlaySE("Coin");
            yield return new WaitForSeconds(2f);
            canvas.enabled = false;
            yield return new WaitForSeconds(1f);
            TransitionController.Instance.ChangeScene("Title");
        }
    }
}