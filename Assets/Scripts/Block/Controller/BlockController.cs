using Common.Controller;
using Common.View;
using Player.Controller;
using Stage.Model;
using UnityEngine;

namespace Block.Controller
{
    public class BlockController : HittableObjectController
    {
        [SerializeField] private GameObject explosion;
        [SerializeField] private float distance = 1f;
        private bool isHit = false;

        public override void OnPlayer()
        {
            if(isHit)
                return;
            if(PlayerController.Instance.PM.IsBoosting || (PivotController.Instance != null && PivotController.Instance.IsOnInvincible))
            {
                isHit = true;
                explosion.SetActive(true);
                SingletonAudio.Instance.PlaySE("Block");
                DestroyedAction.Invoke();
            }
            else if(Vector2.Distance(PlayerController.Instance.transform.position, transform.position) <= distance)
            {
                isHit = true;
                PlayerController.Instance.Dead();
            }
        }
    }
}
