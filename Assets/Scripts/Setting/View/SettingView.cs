using UnityEngine;

namespace Setting.View
{
    public class SettingView : MonoBehaviour
    {
        [SerializeField] private Canvas canvas;
        [SerializeField] private GameObject closeButton;
        [SerializeField] private GameObject backButton;
        [SerializeField] private Animator backButtonAnimator;

        public void Open(string sceneName)
        {
            canvas.enabled = true;
            if(sceneName == "Stage")
            {
                backButton.SetActive(true);
                backButtonAnimator.Play("Stage");
            }
            else
                backButton.SetActive(false);
        }

        public void Close()
        {
            canvas.enabled = false;
        }

    }
}