using Common.View;
using Map.Controller;
using UnityEngine;

namespace Map.View
{
    public class MapIcon : MonoBehaviour
    {
        [SerializeField] private UIAnimation iconBase;
        [SerializeField] private UIAnimation number10;
        [SerializeField] private UIAnimation number1;
        private int id;

        public void SetNumber(int id)
        {
            this.id = id;
            iconBase.PlayAnimation("Idle" + (id % 3));
            number1.PlayAnimation((id % 10).ToString());
            number10.PlayAnimation((id / 10).ToString());
        }

        public void OnClick()
        {
            MapController.Instance.InvokeStage(id);
        }
    }
}