using UnityEngine;

namespace Game.Battle
{
    /// <summary>
    /// 전투 전체 상태를 관리합니다.
    /// 게임 시간, 전투 진행 상태 등을 제공합니다.
    /// </summary>
    public sealed class BattleManager : MonoBehaviour
    {
        public static BattleManager Instance { get; private set; }

        private float gameSeconds;

        private bool isRunning;

        /// <summary>
        /// 현재 전투 시작 이후 경과 시간입니다.
        /// </summary>
        public float CurrentGameSeconds => gameSeconds;


        /// <summary>
        /// 전투 진행 여부입니다.
        /// </summary>
        public bool IsRunning => isRunning;


        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        private void Update()
        {
            if (!isRunning)
                return;

            gameSeconds += Time.deltaTime;
        }

        public void StartBattle()
        {
            isRunning = true;
        }

        public void StopBattle()
        {
            isRunning = false;
        }

        public void ResetBattleTime()
        {
            gameSeconds = 0f;
        }

    }
}