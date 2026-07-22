using Navigation.Algorithm;
using System.Collections.Generic;
using UnityEngine;

namespace Navigation.Runtime
{
    public sealed class NavigationAgent : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float reachThreshold = 0.05f;

        private PathFinder pathFinder;
        private List<Vector2> currentPath;
        private int currentIndex;

        private bool hasPath;
        private float moveSpeed;

        /// <summary>
        /// 현재 이동 가능한 경로를 가지고 있는지 여부
        /// </summary>
        public bool HasPath => hasPath;

        public void Initialize(PathFinder pathFinder, float moveSpeed)
        {
            ResetState();

            this.pathFinder = pathFinder;
            this.moveSpeed = moveSpeed;
        }

        private void Update()
        {
            if (!hasPath || currentPath == null)
                return;

            MoveAlongPath();
        }

        public void SetDestination(Vector2 targetWorldPosition)
        {
            Vector2 start = transform.position;

            currentPath = pathFinder.FindPath(start, targetWorldPosition);

            currentIndex = 0;
            hasPath = currentPath != null && currentPath.Count > 0;

        }

        private void MoveAlongPath()
        {
            if (!hasPath)
                return;

            if (currentIndex >= currentPath.Count)
            {
                hasPath = false;
                return;
            }

            Vector2 target = currentPath[currentIndex];
            Vector2 current = transform.position;

            transform.position = Vector2.MoveTowards(
                current,
                target,
                moveSpeed * Time.deltaTime
            );

            // 이동 후 위치로 도착 판정
            if (Vector2.Distance((Vector2)transform.position, target) <= reachThreshold)
            {
                currentIndex++;

                if (currentIndex >= currentPath.Count)
                {
                    hasPath = false;
                }
            }
        }

        internal void Stop()
        {
            hasPath = false;
        }
        public void ResetState()
        {
            currentPath = null;
            currentIndex = 0;
            hasPath = false;
        }
    }
}