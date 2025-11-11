using System;
using System.Collections.Generic;
using System.Linq;

namespace задача5_сем3
{
    public class Heap<T>
    {
        private T[] _elements;
        private int _size;
        private readonly IComparer<T> _comparer;

        public Heap(int capacity, IComparer<T> comparer = null)
        {
            if (capacity < 0)
                throw new ArgumentException("Capacity cannot be negative", nameof(capacity));

            _elements = new T[capacity];
            _size = 0;
            _comparer = comparer ?? Comparer<T>.Default;
        }

        public Heap(IEnumerable<T> collection, IComparer<T> comparer = null)
        {
            if (collection == null)
                throw new ArgumentNullException(nameof(collection), "Collection cannot be null");

            _comparer = comparer ?? Comparer<T>.Default;
            _elements = collection.ToArray();
            _size = _elements.Length;

            for (int i = (_size - 1) / 2; i >= 0; i--)
            {
                HeapifyDown(i);
            }
        }

        public Heap(IEnumerable<T> collection, Comparison<T> comparison)
            : this(collection, Comparer<T>.Create(comparison))
        {
        }

        public Heap(int capacity, Comparison<T> comparison)
            : this(capacity, Comparer<T>.Create(comparison))
        {
        }

        public int Count { get { return _size; } }
        public bool IsEmpty { get { return _size == 0; } }
        public int Capacity { get { return _elements.Length; } }

        public T PeekMax()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Куча пуста");
            return _elements[0];
        }

        public T ExtractMax()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Куча пуста");

            T max = _elements[0];
            _elements[0] = _elements[_size - 1];
            _size--;
            if (!IsEmpty)
                HeapifyDown(0);

            return max;
        }

        public void IncreaseKey(int index, T newValue)
        {
            if (index < 0 || index >= _size)
                throw new ArgumentOutOfRangeException(nameof(index), $"Index must be between 0 and {_size - 1}");

            if (_comparer.Compare(newValue, _elements[index]) < 0)
                throw new ArgumentException("New value must be greater than current value for max-heap");

            _elements[index] = newValue;
            HeapifyUp(index);
        }

        public void Add(T item)
        {
            EnsureCapacity();
            _elements[_size] = item;
            _size++;
            HeapifyUp(_size - 1);
        }

        public Heap<T> Merge(Heap<T> otherHeap)
        {
            if (otherHeap == null)
                throw new ArgumentNullException(nameof(otherHeap), "Нет второй кучи");

            if (!_comparer.Equals(otherHeap._comparer))
                throw new InvalidOperationException("Cannot merge heaps with different comparers");

            int newSize = _size + otherHeap._size;
            T[] mergedElements = new T[newSize];

            Array.Copy(_elements, 0, mergedElements, 0, _size);
            Array.Copy(otherHeap._elements, 0, mergedElements, _size, otherHeap._size);

            return new Heap<T>(mergedElements, _comparer);
        }

        private int GetParentIndex(int index) => (index - 1) / 2;
        private int GetLeftChildIndex(int index) => 2 * index + 1;
        private int GetRightChildIndex(int index) => 2 * index + 2;

        private bool HasLeftChild(int index)
        {
            return GetLeftChildIndex(index) < _size;
        }

        private bool HasRightChild(int index)
        {
            return GetRightChildIndex(index) < _size;
        }

        private void HeapifyUp(int index)
        {
            while (index > 0)
            {
                int parentIndex = GetParentIndex(index);

                if (_comparer.Compare(_elements[index], _elements[parentIndex]) <= 0)
                    break;

                Swap(index, parentIndex);
                index = parentIndex;
            }
        }

        private void HeapifyDown(int index)
        {
            while (HasLeftChild(index))
            {
                int largestChildIndex = GetLeftChildIndex(index);

                if (HasRightChild(index) &&
                    _comparer.Compare(_elements[GetRightChildIndex(index)], _elements[largestChildIndex]) > 0)
                {
                    largestChildIndex = GetRightChildIndex(index);
                }

                if (_comparer.Compare(_elements[index], _elements[largestChildIndex]) >= 0)
                    break;

                Swap(index, largestChildIndex);
                index = largestChildIndex;
            }
        }

        private void Swap(int i, int j)
        {
            T temp = _elements[i];
            _elements[i] = _elements[j];
            _elements[j] = temp;
        }

        private void EnsureCapacity()
        {
            if (_size == _elements.Length)
            {
                int newCapacity = _elements.Length == 0 ? 4 : _elements.Length * 2;
                T[] newArray = new T[newCapacity];
                Array.Copy(_elements, newArray, _size);
                _elements = newArray;
            }
        }

        public bool IsValidHeap()
        {
            for (int i = 0; i < _size; i++)
            {
                int leftChildIndex = GetLeftChildIndex(i);
                int rightChildIndex = GetRightChildIndex(i);

                if (leftChildIndex < _size && _comparer.Compare(_elements[i], _elements[leftChildIndex]) < 0)
                    return false;

                if (rightChildIndex < _size && _comparer.Compare(_elements[i], _elements[rightChildIndex]) < 0)
                    return false;
            }
            return true;
        }

        public int IndexOf(T item)
        {
            for (int i = 0; i < _size; i++)
            {
                if (EqualityComparer<T>.Default.Equals(_elements[i], item))
                    return i;
            }
            return -1;
        }

        public void Print()
        {
            for (int i = 0; i < _size; i++)
                Console.Write(_elements[i] + " ");
            Console.WriteLine();
        }
    }
}