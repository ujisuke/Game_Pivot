using Stage.Controller;
using UnityEngine;

namespace Common.Controller
{
    public class Area : MonoBehaviour
    {
        public void OnEnterProhibit()
        {
            StageController.Instance.IsOnProhibit = true;
        }

        public void OnExitProhibit()
        {
            StageController.Instance.IsOnProhibit = false;
        }

        public void OnEnterInvincible()
        {
            StageController.Instance.IsOnInvincible = true;
        }

        public void OnExitInvincible()
        {
            StageController.Instance.IsOnInvincible = false;
        }
    }
}