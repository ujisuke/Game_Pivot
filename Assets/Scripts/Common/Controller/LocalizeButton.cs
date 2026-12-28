using Common.View;
using UnityEngine;

namespace Common.Controller
{
    public class LocalizeButton : MonoBehaviour
    {
        [SerializeField] private UIAnimation button;
        [SerializeField] private UIAnimation anotherButton;
        [SerializeField] private string language;

        private void Update()
        {
            if(PlayerPrefs.GetString("Localize", "EN") == language)
                button.PlayAnimation("True");
            else
                button.PlayAnimation("False");
        }

        public void SetLanguage()
        {
            PlayerPrefs.SetString("Localize", language);
            button.PlayAnimation("True");
            anotherButton.PlayAnimation("False");
            SingletonAudio.Instance.PlaySE("Button");
        }
    }
}