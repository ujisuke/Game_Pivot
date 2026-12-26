using Common.Controller;
using Common.Cursor;
using Stage.Controller;
using Stage.Model;

namespace Player.Controller
{
    public class PlayerStateStop : IState
    {
        private readonly PlayerController pC;
        public PlayerStateStop(PlayerController pC) => this.pC = pC;
        
        public void OnEnter()
        {
            CursorAnimation.Instance.PlayAnimation("Idle");
        }

        public void OnUpdate()
        {

        }

        public void OnExit()
        {

        }
    }
}