using Common.Controller;
using Switch.View;
using UnityEngine;

namespace Switch.Controller
{
    public class SwitchController : HittableObjectController
    {
        [SerializeField] private Animator activatedObject;
        [SerializeField] private SwitchView sV;

        protected override void Start()
        {
            sV.Initialize(activatedObject);
            base.Start();
        }
        
        public override void OnPlayer()
        {
            sV.OnDestroyObject(activatedObject);
            DestroyedAction.Invoke();
        }
    }
}
