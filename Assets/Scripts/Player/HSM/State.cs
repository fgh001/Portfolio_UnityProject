using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Game.HSM
{
    public abstract class State
    {
        protected string stateName;
        protected Player player;
        protected StateMachine machine;
        protected float timeTiemr;

        public State(string stateName, Player player, StateMachine machine)
        {
            this.stateName = stateName;
            this.player = player;
            this.machine = machine;
        }

        public void OnEnter()
        {
            Enter();

            //Debug.Log($"Change State: {stateName}");
        }

        public void OnExit()
        {
            Exit();
        }

        public void OnUpdate(float dt)
        {
            State state = Transition();
            if(state != null && state != machine.ActiveState && timeTiemr <= 0)
            {
                player._StateMachine.ChangeState(state);
                return;
            }

            Update(dt);
        }

        protected virtual State Transition()
        {
            return null;
        }

        protected virtual void Enter()
        {

        }

        protected virtual void Exit()
        {

        }

        protected virtual void Update(float dt)
        {
            if (timeTiemr > 0) timeTiemr -= dt;
        }
    }

}