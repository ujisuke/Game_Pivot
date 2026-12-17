using Common.Controller;
using Switch.View;
using UnityEngine;

namespace Switch.Controller
{
    public class SwitchController : HittableObjectController
    {
        [SerializeField] private Animator activatedObject;
        [SerializeField] private SwitchView sV;

        protected override void OnEnable()
        {
            if(!isAfterHiding)
                sV.Initialize(activatedObject);
            base.OnEnable();
        }
        
        public override void OnPlayer()
        {
            sV.OnDestroyObject(activatedObject);
            DestroyedAction.Invoke();
        }
    }
}
