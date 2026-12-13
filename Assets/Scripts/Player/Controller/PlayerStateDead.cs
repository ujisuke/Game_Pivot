using Common.Controller;
using Stage.Controller;
using Stage.Model;

namespace Player.Controller
{
    public class PlayerStateDead : IState
    {
        private PlayerController pC;
        public PlayerStateDead(PlayerController pC) => this.pC = pC;
        
        public void OnEnter()
        {
            StageController.Instance.PlayFaceAnimation("Destroyed");
            StageController.Instance.PlayerDestroyedAction.Invoke();
            StageModel.Instance.UpdatePlayer();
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