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
            if(sceneName == "Title")
                backButton.SetActive(false);
            else if(sceneName == "Map")
            {
                backButton.SetActive(true);
                backButtonAnimator.Play("Map");
            }
            else
            {
                backButton.SetActive(true);
                backButtonAnimator.Play("Stage");
            }
        }

        public void Close()
        {
            canvas.enabled = false;
        }

    }
}