using System;
using Common.View;
using UnityEngine;

namespace Common.Controller
{
    public class MyObjectController : MonoBehaviour
    {
        [SerializeField] private StateMachine sM;
        public StateMachine SM => sM;
        public Action InitializedAction;
        public Action DestroyedAction;
        //[SerializeField] private PlayerParameter playerParameter;
        //public PlayerParameter PlayerParameter => playerParameter;
        [SerializeField] protected MyObjectView mV;
        public MyObjectView MV => mV;
        [SerializeField] private float initializeDelay = 0f;
        [SerializeField] private float destroyDelay = 0.2f;
        
        protected virtual void Start()
        {
            sM.Initialize(new MyObjectStateInitial(this));
            mV.Initialize(this, initializeDelay);
        }

        public virtual void OnDestroyObject()
        {
            mV.DestroyObject(destroyDelay);
        }

        public void Activate()
        {
            mV.Activate();
        }
    }
}
