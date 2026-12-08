using Common.Controller;
using Common.View;
using Stage.Model;
using UnityEngine;

namespace Block.Controller
{
    public class BlockController : HittableObjectController
    {
        public override void OnPlayer()
        {
            if(StageModel.Instance.PC.PM.IsBoosting)
                IsDestroyed = true;
            else
                StageModel.Instance.PC.Dead();
        }
    }
}
