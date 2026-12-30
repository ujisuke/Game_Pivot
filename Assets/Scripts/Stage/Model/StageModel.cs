using System.Collections.Generic;
using Achievements;
using Coin.Controller;
using Player.Controller;
using Stage.Controller;
using Unity.Mathematics;
using UnityEngine;

namespace Stage.Model
{
    public class StageModel
    {
        private static StageModel instance;
        public static StageModel Instance => instance ?? new StageModel();
        private int coinCount;
        public bool IsClear => coinCount == 0;
        private static readonly List<int> lastStageList = new(){5, 10, 15, 20, 101, 102, 103, 104};
        private int targetShot = 0;
        public int TargetShot => targetShot;
        private int shot = 0;
        public int Shot => shot;
        private float targetTime = 0f;
        public float TargetTime => targetTime;
        private float time = 0f;
        public float Time => time;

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

        public void Save()
        {
            int currentStage = int.Parse(StageController.Instance.gameObject.scene.name);
            if(currentStage > 100)
            {
                PlayerPrefs.SetString(currentStage.ToString(), "True");
                SteamAchievement.UnlockAchievement(currentStage.ToString());
                return;
            }
            if(PlayerPrefs.GetInt("Stage", 0) > currentStage)
                return;
            if(lastStageList.Contains(currentStage))
            {
                PlayerPrefs.SetString("IsUnlocking", "True");
                SteamAchievement.UnlockAchievement(currentStage.ToString());
            }
            if(currentStage != 25)
                PlayerPrefs.SetInt("Stage", currentStage + 1);
            else
            {
                PlayerPrefs.SetInt("Stage", 25);
                PlayerPrefs.SetString("IsCleared", "True");
                SteamAchievement.UnlockAchievement("Clear");
            }
        }

        public string GetNextSceneName()
        {
            int currentStage = int.Parse(StageController.Instance.gameObject.scene.name);
            if(lastStageList.Contains(currentStage))
                return "Map";
            else if(currentStage == 25)
                return "Ending";
            return (currentStage + 1).ToString();
        }

        public void SetData(int targetShot, float targetTime)
        {
            this.targetShot = targetShot;
            this.targetTime = targetTime;
        }

        public string EvaluateScore()
        {
            float score = shot + time - targetShot - targetTime;
            if(score < 2)
                return "Peak";
            if(score < 6)
                return "Nice";
            if(score < 10)
                return "OK";
            return "BelowAverage";
        }

        public void UpdateShot()
        {
            shot = math.min(shot + 1, 99);
        }

        public void UpdateTime()
        {
            time = math.min(time + UnityEngine.Time.deltaTime, 999.9f);
        }
    }
}