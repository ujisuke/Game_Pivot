using System.Collections.Generic;
using Common.View;
using Player.View;
using UnityEngine;
using UnityEngine.UI;

namespace Title.View
{
    public class TitleView : MonoBehaviour
    {
        [SerializeField] private Image pivot;
        [SerializeField] private Image line;
        [SerializeField] private Image player;
        [SerializeField] private List<LineFactor> factorList;
        [SerializeField] private float angle;

        public void Initialize()
        {
            for(int i = 0 ; i < factorList.Count; i++)
                factorList[i].Initialize(i, factorList.Count);
            int r = Random.Range(0,360);
            Vector2 pivotPosition = pivot.rectTransform.position;
            player.rectTransform.RotateAround(pivotPosition, Vector3.forward, r);
            line.rectTransform.RotateAround(pivotPosition, Vector3.forward, r);
        }

        public void Rotate()
        {
            Vector2 pivotPosition = pivot.rectTransform.position;
            player.rectTransform.RotateAround(pivotPosition, Vector3.forward, angle * Time.deltaTime);
            line.rectTransform.RotateAround(pivotPosition, Vector3.forward, angle * Time.deltaTime);
        }
    }
}