using UnityEngine;

namespace Stage.Controller
{
    public class IgnoreClick : MonoBehaviour
    {
        public void OnMouseEnter()
        {
            StageController.Instance.IsOnUI = true;
        }

        public void OnMouseExit()
        {
            StageController.Instance.IsOnUI = false;
        }
    }
}