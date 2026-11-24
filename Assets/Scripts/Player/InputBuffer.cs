using System.Collections.Generic;
using UnityEngine;

namespace Game
{
   
    public class InputBuffer : MonoBehaviour
    {
        [Tooltip("按键输入的有效缓冲时间，单位秒")]
        public float bufferWindow = 0.15f;

        private readonly Dictionary<string, float> _bufferTimes = new Dictionary<string, float>();

        public float InputX { get; private set; }

        public float InputY { get; private set; }

        void Update()
        {
            InputX = Input.GetAxisRaw("Horizontal");
            InputY = Input.GetAxisRaw("Vertical");

            if (Input.GetKeyDown(KeyCode.Space)) _bufferTimes["jump"] = Time.time;

            CleanupExpired();
        }

        public bool Consume(string action)
        {
            if (_bufferTimes.TryGetValue(action, out float pressTime))
            {
                if (Time.time - pressTime <= bufferWindow)
                {
                    _bufferTimes.Remove(action);
                    return true;
                }

                _bufferTimes.Remove(action);
            }

            return false;
        }

        public bool HasPending(string action)
        {
            return _bufferTimes.TryGetValue(action, out float pressTime) && Time.time - pressTime <= bufferWindow;
        }

        private void CleanupExpired()
        {
            List<string> expiredKeys = null;

            foreach (var pair in _bufferTimes)
            {
                if (Time.time - pair.Value > bufferWindow)
                {
                    if (expiredKeys == null)
                    {
                        expiredKeys = new List<string>();
                    }

                    expiredKeys.Add(pair.Key);
                }
            }

            if (expiredKeys == null)
            {
                return;
            }

            foreach (string key in expiredKeys)
            {
                _bufferTimes.Remove(key);
            }
        }
    }

}