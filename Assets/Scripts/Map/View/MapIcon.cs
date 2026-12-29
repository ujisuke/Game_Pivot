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
        private int currentStage;

        public void SetNumber(int id)
        {
            this.id = id;
            currentStage = PlayerPrefs.GetInt("Stage", 0);

            if(id > 100)
            {
                if(currentStage <= (id + 1) % 100 * 5 && !(id == 104 && PlayerPrefs.GetString("IsCleared", "False") == "True"))
                {
                    gameObject.SetActive(false);
                    return;
                }
                iconBase.PlayAnimation("Idle");
                number1.PlayAnimation((id % 100).ToString());
                number10.PlayAnimation("X");
                return;
            }
            else if(currentStage < id)
                iconBase.PlayAnimation("Hide");
            else
                iconBase.PlayAnimation("Idle");
            number1.PlayAnimation((id % 10).ToString());
            number10.PlayAnimation((id / 10).ToString());
        }

        public void SetEnding()
        {
            currentStage = PlayerPrefs.GetInt("Stage", 0);
            if(PlayerPrefs.GetString("IsCleared", "False") == "True")
                iconBase.PlayAnimation("Idle");
            else
                iconBase.PlayAnimation("Hide");            
        }

        public void OnClick()
        {
            if(currentStage >= id || id > 100)
                MapController.Instance.InvokeStage(id);
        }

        public void OnClickEnding()
        {
            if(currentStage == 25)
                MapController.Instance.InvokeEnding();
        }
    }
}