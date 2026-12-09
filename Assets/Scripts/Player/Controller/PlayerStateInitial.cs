using Common.Controller;
using Player.Model;
using Stage.Model;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Player.Controller
{
    public class PlayerStateInitial : IState
    {
        private PlayerController pC;
        public PlayerStateInitial(PlayerController pC) => this.pC = pC;
        
        public void OnEnter()
        {
            StageModel.Instance.UpdatePlayer(pC);
        }

        public void OnUpdate()
        {
            pC.SM.ChangeState(new PlayerStateIdle(pC));
        }

        public void OnExit()
        {

        }
    }
}