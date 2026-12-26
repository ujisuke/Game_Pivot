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
            if(PivotController.Instance == null || PlayerController.Instance.PM.IsBoosting || PivotController.Instance.IsOnInvincible)
            {
                SingletonAudio.Instance.PlaySE("Block");
                DestroyedAction.Invoke();
            }
            else
                PlayerController.Instance.Dead();
        }
    }
}
