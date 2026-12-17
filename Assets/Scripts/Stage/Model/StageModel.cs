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
    }
}