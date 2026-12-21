using System;
using System.Collections.Generic;
using UnityEngine;

namespace Stage.View
{
    public class Number : MonoBehaviour
    {
        [SerializeField] private List<Animator> numberList;
        [SerializeField] private int dot = 0;

        public void Set(float number)
        {
            int factor = 1;
            for(int i = 0; i < dot; i++)
                factor *= 10;
            int fixedNumber = (int)(number * factor); 
            for(int i = numberList.Count - 1; i >= 0; i--)
            {
                numberList[i].Play((fixedNumber % 10).ToString());
                fixedNumber /= 10;
            }
        } 
    }
}