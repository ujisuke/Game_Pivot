using UnityEngine;

namespace Common.Controller
{
    public interface IState
    {
        void OnEnter();
        void OnUpdate();
        void OnExit();
    }
}