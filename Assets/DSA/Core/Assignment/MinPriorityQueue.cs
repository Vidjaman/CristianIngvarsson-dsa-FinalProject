using System;
using System.Collections.Generic;

namespace FrontierDispatch.Core
{
    // Assignment Phase 3. Implement as a binary min-heap.

    /// <summary>
    /// A minimum-priority queue implemented as a binary min-heap.
    ///
    /// Items with lower integer priority values should be returned before
    /// items with higher priority values.
    ///
    /// This class is intentionally incomplete in the assignment starter.
    /// </summary>
    public sealed class MinPriorityQueue<T>
    {
        // The list stores the physical representation of the binary heap.
        // Your implementation is responsible for preserving the min-heap invariant.
        private readonly List<Entry> _heap = new List<Entry>();

        /// <summary>
        /// Number of items currently stored in the queue.
        /// </summary>
        public int Count => _heap.Count;

        /// <summary>
        /// Adds an item with the supplied priority.
        /// Lower priority values are removed before higher priority values.
        /// </summary>
        public void Enqueue(T item, int priority)
        {
            // TODO: insert the new entry and restore the min-heap invariant.
            _heap.Add(new Entry(item, priority));
            SiftUp(Count - 1);

            //throw new NotImplementedException();
        }

        /// <summary>
        /// Returns the minimum-priority item without removing it.
        /// </summary>
        /// <exception cref="InvalidOperationException">
        /// Thrown when the queue is empty.
        /// </exception>
        public T Peek()
        {
            // TODO: return the current minimum without changing the queue.
            if (Count == 0)
            {
                throw new InvalidOperationException();
            }
            return _heap[0].Item;
            //throw new NotImplementedException();
        }
        private void SiftUp(int index)
        {
            int parentIndex = ParentIndex(index);
            if (_heap[parentIndex].Priority > _heap[index].Priority)
            {
                Switch(parentIndex,index);
                SiftUp(parentIndex);
            }
            
        }
        private bool ContainsIndex(int index)
        {
            return index <= _heap.Count - 1;
        }
        private void Switch(int a, int b)
        {
            Entry temp = _heap[a];
            _heap[a] = _heap[b];
            _heap[b] = temp;
        }
        private static int ParentIndex(int index)
        {
            return (index -1 ) / 2;
        }
        private static int LeftChildIndex(int index)
        {
            return (2 * index) + 1;
        }
        private static int RightChildIndex(int index)
        {
            return (2 * index) + 2;
        }

        /// <summary>
        /// Removes and returns the minimum-priority item.
        /// </summary>
        /// <exception cref="InvalidOperationException">
        /// Thrown when the queue is empty.
        /// </exception>
        /// 

        public T Dequeue()
        {
            if (Count == 0)
            {
                throw new InvalidOperationException();
            }
            // TODO: remove the minimum item and restore the min-heap invariant.
            T oldRoot = _heap[0].Item;

            _heap[0]= _heap[Count-1];

            _heap.RemoveAt(Count - 1);

            SiftDown(0);

            return oldRoot;
            //throw new NotImplementedException();
        }
        private void SiftDown(int index)
        {
            int lowerIndex = LeftChildIndex(index);
            if (!ContainsIndex(lowerIndex))
                return;
            int rightChildIndex = RightChildIndex(index);


            Entry lowerChild = _heap[lowerIndex];

            if (ContainsIndex(rightChildIndex) && _heap[rightChildIndex].Priority < lowerChild.Priority)
            {
                lowerChild = _heap[rightChildIndex];
                lowerIndex = rightChildIndex;
            }
            if (_heap[index].Priority > lowerChild.Priority)
            {
                Switch(index, lowerIndex);
                SiftDown(lowerIndex);
            }
        }

        /// <summary>
        /// Stores one item together with the priority used by the heap.
        /// </summary>
        private readonly struct Entry
        {
            public Entry(T item, int priority)
            {
                Item = item;
                Priority = priority;
            }

            public T Item { get; }
            public int Priority { get; }
        }
    }
}
