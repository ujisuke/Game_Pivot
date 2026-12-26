using System.Collections.Generic;
using Common.Controller;
using Common.View;
using Switch.View;
using UnityEngine;

namespace Switch.Controller
{
    public class AreaSwitchController : HittableObjectController
    {
        [SerializeField] private List<Animator> activatedObjectList;
        [SerializeField] private AreaSwitchView aSV;

        protected override void OnEnable()
        {
            if(!isAfterHiding)
                aSV.Initialize(activatedObjectList);
            base.OnEnable();
        }
        
        public override void OnPlayer()
        {
            SingletonAudio.Instance.PlaySE("Switch");
            aSV.OnDestroyObject(activatedObjectList);
            DestroyedAction.Invoke();
        }
    }
}
