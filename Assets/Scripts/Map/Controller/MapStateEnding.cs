using Common.Controller;
using Common.View;
using Transition.Controller;

namespace Map.Controller
{
    public class MapStateEnding : IState
    {
        private readonly MapController mC;
        public MapStateEnding(MapController mC) => this.mC = mC;

        public void OnEnter()
        {
            SingletonAudio.Instance.PlaySE("Button");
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