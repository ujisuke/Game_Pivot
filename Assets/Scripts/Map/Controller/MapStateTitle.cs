using Common.Controller;
using Transition.Controller;

namespace Map.Controller
{
    public class MapStateTitle : IState
    {
        private readonly MapController mC;
        public MapStateTitle(MapController mC) => this.mC = mC;

        public void OnEnter()
        {
            TransitionController.Instance.ChangeScene("Title");
        }

        public void OnUpdate()
        {
            
        }

        public void OnExit()
        {
            
        }
    }
}