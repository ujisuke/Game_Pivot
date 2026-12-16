using Common.Controller;
using Common.View;
using Player.Controller;
using Stage.Model;
using UnityEngine;

namespace Block.Controller
{
    public class BlockController : HittableObjectController
    {
        public override void OnPlayer()
        {
            if(PlayerController.Instance.PM.IsBoosting || PlayerController.Instance.IsInvincible)
                DestroyedAction.Invoke();
            else
                PlayerController.Instance.Dead();
        }
    }
}
