using Common.Controller;
using Player.Model;
using Stage.Model;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Player.Controller
{
    public class PlayerStateDead : IState
    {
        private PlayerController pC;
        public PlayerStateDead(PlayerController pC) => this.pC = pC;
        
        public void OnEnter()
        {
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