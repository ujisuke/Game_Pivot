using Common.Controller;
using Transition.Controller;

namespace Map.Controller
{
    public class MapStateEnding : IState
    {
        private readonly MapController mC;
        public MapStateEnding(MapController mC) => this.mC = mC;

        public void OnEnter()
        {
            TransitionController.Instance.ChangeScene("Ending");
        }

        public void OnUpdate()
        {
            
        }

        public void OnExit()
        {
            
        }
    }
}