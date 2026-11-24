using UnityEngine;

namespace Game
{
    public class Vector3SmoothDamp
    {
        public Vector3 Current { get; private set; }

        private Vector3 _currentVelocity = Vector3.zero;

        public Vector3SmoothDamp(Vector3 initial)
        {
            Current = initial;
        }

        public void Tick(Vector3 targetPos, float smoothTime, float dt, float maxSpeed = Mathf.Infinity)
        {
            if (smoothTime <= 0f)
            {
                Current = targetPos;
                _currentVelocity = Vector3.zero;
                return;
            }

            Current = Vector3.SmoothDamp(
                Current,
                targetPos,
                ref _currentVelocity,
                smoothTime,
                maxSpeed,
                dt
            );
        }
    }
}