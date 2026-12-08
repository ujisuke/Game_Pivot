using Common.View;
using UnityEngine;

namespace Common.Controller
{
    public class HittableObjectController : MonoBehaviour
    {
        [SerializeField] private StateMachine sM;
        public StateMachine SM => sM;
        public bool IsDestroyed { get; protected set; }
        //[SerializeField] private PlayerParameter playerParameter;
        //public PlayerParameter PlayerParameter => playerParameter;
        [SerializeField] private HittableObjectView hV;
        
        private void Start()
        {
            IsDestroyed = false;
            sM.Initialize(new HittableStateIdle(this));
            hV.Initialize(this);
        }

        public void OnTriggerEnter2D(Collider2D collision)
        {
            if(IsDestroyed)
                return;
            OnPlayer();
        }

        public virtual void OnPlayer()
        {
            IsDestroyed = true;
        }

        public virtual void OnDestroy()
        {
            hV.DestroyObject();
        }
    }
}
