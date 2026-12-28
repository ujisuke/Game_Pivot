using Common.View;
using Invincible.Controller;
using Stage.Controller;
using UnityEngine;

namespace Player.Controller
{
    public class PivotController : MonoBehaviour
    {
        public static PivotController Instance { get; private set; }
        private bool isOnInvincible = false;
        public bool IsOnInvincible => isOnInvincible;
        [SerializeField] private Animator animator;

        private void Start()
        {
            Instance = this;
            isOnInvincible = StageController.Instance.IsOnInvincible;
            if(isOnInvincible)
                animator.Play("InvincibleIdle");
            SingletonAudio.Instance.PlaySE(isOnInvincible ? "Invincible" : "Rotate");
        }

        private void OnDestroy()
        {
            if(Instance == this)
               Instance = null;
        }
    }
}