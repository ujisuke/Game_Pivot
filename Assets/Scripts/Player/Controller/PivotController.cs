using Invincible.Controller;
using UnityEngine;

namespace Player.Controller
{
    public class PivotController : MonoBehaviour
    {
        public static PivotController Instance { get; private set; }
        private bool isOnInvincible = false;
        public bool IsOnInvincible => isOnInvincible;

        private void Start()
        {
            Instance = this;
        }

        public void OnTriggerEnter2D(Collider2D collision)
        {
            if(collision.GetComponent<InvincibleController>())
                isOnInvincible = true;
        }

        public void OnTriggerExit2D(Collider2D collision)
        {
            if(collision.GetComponent<InvincibleController>())
                isOnInvincible = false;
        }
    }
}