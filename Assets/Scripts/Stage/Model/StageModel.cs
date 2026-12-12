using System.Collections.Generic;
using Coin.Controller;
using Player.Controller;
using Stage.Controller;
using UnityEngine;

namespace Stage.Model
{
    public class StageModel
    {
        public static StageModel Instance { get; private set;}
        public PlayerController PC { get; private set; }
        private readonly List<CoinController> coinList = new();

        public StageModel()
        {

        }

        public static void Initialize()
        {
            Instance = new StageModel();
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