using Common.View;
using Save.Controller;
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
            if(SaveSystem.Instance.GetString("Localize") == language)
                button.PlayAnimation("True");
            else
                button.PlayAnimation("False");
        }

        public void SetLanguage()
        {
            SaveSystem.Instance.SetString("Localize", language);
            button.PlayAnimation("True");
            anotherButton.PlayAnimation("False");
            SingletonAudio.Instance.PlaySE("Button");
        }
    }
}