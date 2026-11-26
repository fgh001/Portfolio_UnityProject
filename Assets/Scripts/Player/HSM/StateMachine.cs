using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Player.HSM
{

    public class StateMachine
    {
        private State currentState;

        public State ActiveState => currentState;

        public void InitState(State state)
        {
            currentState = state;
            currentState.OnEnter();
        }

        public void ChangeState(State state)
        {
            currentState.OnExit();
            currentState = state;
            currentState.OnEnter();
        }

        public void Update(float dt)
        {
            currentState.OnUpdate(dt);
        }

        public bool IsState(State compare)
        {
            return currentState == compare;
        }
    }
}
