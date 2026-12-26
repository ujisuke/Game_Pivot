using Common.Controller;
using Common.View;
using Stage.Controller;
using Stage.Model;

namespace Coin.Controller
{
    public class CoinController : HittableObjectController
    {
        protected override void OnEnable()
        {
            if(!isAfterHiding)
                StageModel.Instance.UpdateCoin(true);
            base.OnEnable();
        }

        public override void OnPlayer()
        {
            SingletonAudio.Instance.PlaySE("Coin");
            DestroyedAction.Invoke();
        }

        public override void OnDestroyObject()
        {
            StageModel.Instance.UpdateCoin(false);
            base.OnDestroyObject();
        }
    }
}
