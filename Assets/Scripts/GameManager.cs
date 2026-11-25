using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    public class GameManager : MonoBehaviour
    {
        private static GameManager instance;

        public static GameManager Instance => instance;

        public ConfigManager Config { get; private set; }

        private void Awake()
        {
            QualitySettings.vSyncCount = 0;        // 关闭垂直同步
            Application.targetFrameRate = 100; // 设置目标帧率

            if (instance != null)
            {
                Destroy(gameObject);
            }
            else
            {
                instance = this;
                DontDestroyOnLoad(gameObject);

                Config = new ConfigManager();
            }

            Debug.Log("Game start load...");
        }

        private void OnDestroy()
        {
            Config?.Dispose();
        }
    }

}