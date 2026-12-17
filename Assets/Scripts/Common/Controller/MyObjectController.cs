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
        [SerializeField] protected MyObjectView mV;
        public MyObjectView MV => mV;
        [SerializeField] private float initializeDelay = 0f;
        [SerializeField] private float destroyDelay = 0.2f;
        public bool IsHiding = false;
        protected bool isAfterHiding = false;
        
        protected virtual void OnEnable()
        {
            if(IsHiding)
            {
                mV.Hide();
                IsHiding = false;
                isAfterHiding = true;
                return;
            }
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
