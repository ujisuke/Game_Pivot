using Common.Controller;
using Stage.Model;

namespace Coin.Controller
{
    public class CoinController : HittableObjectController
    {
        protected override void Start()
        {
            StageModel.Instance.UpdateCoin(this, true);
            base.Start();
        }

        public override void OnPlayer()
        {
            DestroyedAction.Invoke();
        }

        public override void OnDestroyObject()
        {
            StageModel.Instance.UpdateCoin(this, false);
            base.OnDestroyObject();
        }
    }
}
