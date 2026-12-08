using Player.Controller;
using Player.Data;
using UnityEngine;

namespace Player.Model
{
    public class PlayerModel
    {
        private GameObject playerObject;
        private PlayerParameter playerParameter;
        
        public PlayerModel(PlayerController pC)
        {
            playerObject = pC.gameObject;
            playerParameter = pC.PlayerParameter;
        }

        public void Move(Vector2 input)
        {
            playerObject.transform.position += new Vector3(input.x * playerParameter.MoveSpeed * Time.deltaTime, 0f);
        }
    }
}