using System.Collections.Generic;
using Coin.Controller;
using Player.Controller;
using Stage.Controller;
using UnityEngine;

namespace Stage.Model
{
    public class StageModel
    {
        private static StageModel instance;
        public static StageModel Instance => instance ?? new StageModel();
        private int coinCount;
        public bool IsClear => coinCount == 0;
        private List<int> lastStageList = new(){5, 10, 15, 20};

        public StageModel()
        {
            instance = this;
        }

        public void UpdateCoin(bool isActive)
        {
            coinCount += isActive ? 1 : -1;
        }

        public void Reset()
        {
            instance = null;
        }

        public void SetStageName()
        {
            int currentStage = int.Parse(StageController.Instance.gameObject.scene.name);
            if(currentStage != 25 && currentStage == PlayerPrefs.GetInt("Stage", 0))
                PlayerPrefs.SetInt("Stage", currentStage + 1);
        }

        public string GetNextSceneName()
        {
            int currentStage = int.Parse(StageController.Instance.gameObject.scene.name);
            if(lastStageList.Contains(currentStage))
                return "Map";
            else if(currentStage == 25)
                return "End";
            return (currentStage + 1).ToString();
        }
    }
}