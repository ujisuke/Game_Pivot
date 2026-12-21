using Common.Controller;
using Stage.Controller;
using Stage.Model;

namespace Coin.Controller
{
    public class CoinController : HittableObjectController
    {
        protected override void OnEnable()
        {
            if(!isAfterHiding)
                StageController.Instance.UpdateCoin(true);
            base.OnEnable();
        }

        public override void OnPlayer()
        {
            DestroyedAction.Invoke();
        }

        public override void OnDestroyObject()
        {
            StageController.Instance.UpdateCoin(false);
            base.OnDestroyObject();
        }
    }
}
