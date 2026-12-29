using Common.Controller;
using Common.View;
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
            SingletonAudio.Instance.PlaySE("Button");
            if(id > 100)
                TransitionController.Instance.ChangeScene("X" + (id % 100).ToString());
            else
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