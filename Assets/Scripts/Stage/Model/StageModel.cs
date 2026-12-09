using System.Collections.Generic;
using Coin.Controller;
using Player.Controller;
using Stage.Controller;
using UnityEngine;

namespace Stage.Model
{
    public class StageModel
    {
        private StageController sC;
        public static StageModel Instance { get; private set;}
        public PlayerController PC { get; private set; }
        private List<CoinController> coinList = new();

        public StageModel(StageController sC)
        {
            this.sC = sC;
        }

        public static void Initialize(StageController sC)
        {
            Instance = new StageModel(sC);
        }

        public void UpdatePlayer(PlayerController pC = null)
        {
            PC = pC;
        }

        public void UpdateCoin(CoinController cC, bool isActive)
        {
            if(isActive)
                coinList.Add(cC);
            else
                coinList.Remove(cC);
        }

        
    }
}