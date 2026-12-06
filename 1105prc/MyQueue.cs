using System;

namespace Homework
{
    internal class MyQueue<T>
    {
        private T[] _items;
        private int _count;

        public int Count
        {
            get { return _count; }
        }

        public MyQueue(int capacity = 8)
        {
            _items = new T[capacity];
            _count = 0;
        }

        public void Enqueue(T item)
        {
            if (_count == _items.Length)
            {
                Resize();
            }
            _items[_count] = item;
            _count++;
        }

        public T Dequeue()
        {
            if (_count == 0)
            {
                throw new InvalidOperationException("Queue is empty");
            }
            T result = _items[0];
            for (int i = 0; i < _count - 1; i++)
            {
                _items[i] = _items[i + 1];
            }
            _count--;
            _items[_count] = default(T);
            return result;
        }

        public T Peek()
        {
            if (_count == 0)
            {
                throw new InvalidOperationException("Queue is empty");
            }
            return _items[0];
        }

        private void Resize()
        {
            T[] newArr = new T[_items.Length * 2];
            for (int i = 0; i < _count; i++)
            {
                newArr[i] = _items[i];
            }
            _items = newArr;
        }
    }
}