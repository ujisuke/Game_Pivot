using System;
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
        public PlayerView PV => pV;
        [SerializeField] private float destroyDelay = 0.5f;
        public static PlayerController Instance { get; private set; }
        public Action StopAction;
        
        private void Start()
        {
            Instance = this;
            IsDead = false;
            PM = new PlayerModel(playerParameter, maincamera);
            sM.Initialize(new PlayerStateInitial(this));
            pV.Initialize(this);
        }

        public void Dead()
        {
            IsDead = true;
        }

        public void OnDestroyObject()
        {
            pV.DestroyObject(destroyDelay);
        }

        public void InvokeStop()
        {
            StopAction.Invoke();
        }

        public void Teleport(Vector2 to)
        {
            pV.Teleport(to);
        }

        private void Update()
        {
            pV.UpdateRigidBody();
        }
    }
}