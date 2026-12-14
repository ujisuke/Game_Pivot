using Common.Controller;
using Transition.Controller;

namespace Map.Controller
{
    public class MapStateStage : IState
    {
        private readonly MapController mC;
        private int id;
        public MapStateStage(MapController mC, int id)
        {
            this.mC = mC;
            this.id = id;
        }

        public void OnEnter()
        {
            TransitionController.Instance.ChangeScene(id.ToString());
        }

        public void OnUpdate()
        {
            
        }

        public void OnExit()
        {
            
        }
    }
}