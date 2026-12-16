using Player.Controller;
using UnityEngine;

namespace Invincible.Controller
{
    public class InvincibleController : MonoBehaviour
    {
        public void OnMouseEnter()
        {
            PlayerController.Instance.IsOnInvincible = true;
        }

        public void OnMouseExit()
        {
            PlayerController.Instance.IsOnInvincible = false;
        }
    }
}