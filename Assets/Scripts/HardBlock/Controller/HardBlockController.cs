using Common.Controller;
using Common.View;
using Stage.Model;
using UnityEngine;

namespace HardBlock.Controller
{
    public class HardBlockController : HittableObjectController
    {
        public override void OnPlayer()
        {
            StageModel.Instance.PC.Dead();
        }
    }
}
