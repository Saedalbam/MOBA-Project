using System;
using System.Collections.Generic;

namespace Navigation.Algorithm
{
    /// <summary>
    /// A* OpenSet 전용 최소 힙 PriorityQueue
    /// FCost 기준 정렬 
    /// </summary>
    public sealed class PriorityQueue<T> where T : IComparable<T>
    {
        private readonly List<T> _heap = new();

        public int Count => _heap.Count;


        /// <summary>
        /// 요소 추가 
        /// </summary>
        public void Enqueue(T item)
        {
            _heap.Add(item);
            HeapifyUp(_heap.Count - 1);
        }

        /// <summary>
        /// 최우선 요소 제거 및 반환 
        /// </summary>
        public T Dequeue()
        {
            if (_heap.Count == 0)
                throw new InvalidOperationException("Queue is empty.");

            T root = _heap[0];

            int last = _heap.Count - 1;
            _heap[0] = _heap[last];
            _heap.RemoveAt(last);

            if (_heap.Count > 0)
                HeapifyDown(0);

            return root;
        }

        public bool Contains(T item)
        {
            return _heap.Contains(item);
        }

        private void HeapifyUp(int index)
        {
            while (index > 0)
            {
                int parent = (index - 1) / 2;

                if (_heap[index].CompareTo(_heap[parent]) >= 0)
                    break;

                Swap(index, parent);
                index = parent;
            }
        }

        private void HeapifyDown(int index)
        {
            int lastIndex = _heap.Count - 1;

            while (true)
            {
                int left = index * 2 + 1;
                int right = index * 2 + 2;
                int smallest = index;

                if (left <= lastIndex &&
                    _heap[left].CompareTo(_heap[smallest]) < 0)
                {
                    smallest = left;
                }

                if (right <= lastIndex &&
                    _heap[right].CompareTo(_heap[smallest]) < 0)
                {
                    smallest = right;
                }

                if (smallest == index)
                    break;

                Swap(index, smallest);
                index = smallest;
            }
        }

        private void Swap(int a, int b)
        {
            (_heap[a], _heap[b]) = (_heap[b], _heap[a]);
        }

        internal void Clear()
        {
            _heap.Clear();
        }
    }
}