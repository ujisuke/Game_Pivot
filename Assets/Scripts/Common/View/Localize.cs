using UnityEngine;
using UnityEngine.UI;

namespace Common.View
{
    public class Localize : MonoBehaviour
    {
        [SerializeField] private UIAnimation uiAnimation;

        private void Update()
        {
            if(PlayerPrefs.GetString("Localize", "EN") == "JP")
                uiAnimation.PlayAnimation("JP");
            else
                uiAnimation.PlayAnimation("EN");
        }

    }
}