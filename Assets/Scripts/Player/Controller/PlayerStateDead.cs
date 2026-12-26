using Common.Controller;
using Common.Cursor;
using Common.View;
using Stage.Controller;
using Stage.Model;

namespace Player.Controller
{
    public class PlayerStateDead : IState
    {
        private readonly PlayerController pC;
        public PlayerStateDead(PlayerController pC) => this.pC = pC;
        
        public void OnEnter()
        {
            CursorAnimation.Instance.PlayAnimation("Idle");
            SingletonAudio.Instance.PlaySE("Destroyed");
            StageController.Instance.PlayFaceAnimation("Destroyed");
            StageController.Instance.InvokePlayerDestroyed();
            pC.OnDestroyObject();
        }

        public void OnUpdate()
        {

        }

        public void OnExit()
        {

        }
    }
}