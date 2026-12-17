using UnityEngine;

namespace Setting.View
{
    public class SettingView : MonoBehaviour
    {
        [SerializeField] private Canvas canvas;

        public void Open()
        {
            canvas.enabled = true;
        }

        public void Close()
        {
            canvas.enabled = false;
        }

    }
}