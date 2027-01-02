using Save.Controller;
using UnityEngine;
using UnityEngine.UI;

namespace Common.View
{
    public class Localize : MonoBehaviour
    {
        [SerializeField] private UIAnimation uiAnimation;

        private void Update()
        {
            if(SaveSystem.Instance == null)
                return;
            if(SaveSystem.Instance.GetString("Localize") == "JP")
                uiAnimation.PlayAnimation("JP");
            else
                uiAnimation.PlayAnimation("EN");
        }

    }
}