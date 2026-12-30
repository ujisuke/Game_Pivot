using System.Collections.Generic;
using Save.Controller;
using UnityEngine;

namespace Map.View
{
    public class MapView : MonoBehaviour
    {
        [SerializeField] private List<MapIcon> mapIconList = new();
        [SerializeField] private List<MapIcon> exIconList = new();
        [SerializeField] private MapIcon endingIcon;
        [SerializeField] private List<UnlockIcon> unlockIconList = new();

        public void Initialize()
        {
            for(int i = 0; i < mapIconList.Count; i++)
                mapIconList[i].SetNumber(i);
            endingIcon.SetEnding();
            for(int i = 0; i < exIconList.Count; i++)
                exIconList[i].SetNumber(i + 101);
            int currentStage = SaveSystem.Instance.GetInt("Stage");
            for(int i = 0; i < unlockIconList.Count; i++)
            {
                if(SaveSystem.Instance.GetString("IsUnlocking") == "False")
                {    
                    unlockIconList[i].Initialize(false);
                    continue;
                }
                if(i == 0 && currentStage == 6)
                    unlockIconList[i].Initialize(true);
                else if(i == 1 && currentStage == 11)
                    unlockIconList[i].Initialize(true);
                else if(i == 2 && currentStage == 16)
                    unlockIconList[i].Initialize(true);
                else if(i == 3 && currentStage == 21)
                    unlockIconList[i].Initialize(true);
                else
                    unlockIconList[i].Initialize(false);
            }
        }
    }
}