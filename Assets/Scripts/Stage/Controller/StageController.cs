using Common.Controller;
using UnityEngine;

namespace Stage.Controller
{
    public class StageController : MonoBehaviour
    {
        [SerializeField] StateMachine sM;
        public StateMachine SM => sM;

        private void Awake()
        {
            sM.Initialize(new StageStateInitial(this));
        }
    }
}