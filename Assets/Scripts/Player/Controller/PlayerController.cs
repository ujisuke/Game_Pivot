using Common.Controller;
using Player.Data;
using Player.Model;
using Player.View;
using UnityEngine;

namespace Player.Controller
{
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private StateMachine sM;
        public StateMachine SM => sM;
        public PlayerModel PM { get; private set;}
        [SerializeField] private PlayerParameter playerParameter;
        public PlayerParameter PlayerParameter => playerParameter;
        [SerializeField] private Camera maincamera;
        public Camera MainCamera => maincamera;
        public bool IsDead { get; private set; }
        [SerializeField] private PlayerView pV;
        
        private void Start()
        {
            IsDead = false;
            PM = new PlayerModel(this);
            sM.Initialize(new PlayerStateInitial(this));
        }

        public void Dead()
        {
            IsDead = true;
        }

        public void OnDestroy()
        {
            pV.DestroyObject();
        }
    }
}