using Common.Controller;
using Player.Data;
using Player.Model;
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
        
        private void Start()
        {
            PM = new PlayerModel(this);
            sM.Initialize(new PlayerStateIdle(this));
        }
    }
}