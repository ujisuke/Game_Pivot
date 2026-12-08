using Player.Controller;
using UnityEngine;

namespace Stage.Model
{
    public class StageModel
    {
        public static StageModel Instance { get; private set;}
        public PlayerController PC { get; private set; }

        public static void Initialize()
        {
            Instance = new StageModel();
        }

        public void UpdatePlayer(PlayerController pC = null)
        {
            PC = pC;
        }

        
    }
}