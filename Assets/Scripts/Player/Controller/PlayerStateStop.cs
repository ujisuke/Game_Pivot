using Common.Controller;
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

        }

        public void OnUpdate()
        {

        }

        public void OnExit()
        {

        }
    }
}