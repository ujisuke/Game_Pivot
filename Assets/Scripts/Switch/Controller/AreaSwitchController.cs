using System.Collections.Generic;
using Common.Controller;
using Switch.View;
using UnityEngine;

namespace Switch.Controller
{
    public class AreaSwitchController : HittableObjectController
    {
        [SerializeField] private List<Animator> activatedObjectList;
        [SerializeField] private AreaSwitchView aSV;

        protected override void Start()
        {
            aSV.Initialize(activatedObjectList);
            base.Start();
        }
        
        public override void OnPlayer()
        {
            aSV.OnDestroyObject(activatedObjectList);
            DestroyedAction.Invoke();
        }
    }
}
