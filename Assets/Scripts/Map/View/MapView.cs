using System.Collections.Generic;
using UnityEngine;

namespace Map.View
{
    public class MapView : MonoBehaviour
    {
        [SerializeField] private List<MapIcon> mapIconList = new();
        [SerializeField] private MapIcon endingIcon;

        public void Initialize()
        {
            for(int i = 0; i < mapIconList.Count; i++)
                mapIconList[i].SetNumber(i);
            endingIcon.SetEnding();
        }
    }
}