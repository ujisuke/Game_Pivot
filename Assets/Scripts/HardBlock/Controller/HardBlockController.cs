using Common.Controller;
using Common.View;
using Player.Controller;
using Stage.Model;
using UnityEngine;

namespace HardBlock.Controller
{
    public class HardBlockController : HittableObjectController
    {
        public override void OnPlayer()
        {
            if(PivotController.Instance == null || !PivotController.Instance.IsOnInvincible)
                PlayerController.Instance.Dead();
        }
    }
}
