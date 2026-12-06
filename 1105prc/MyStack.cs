using System;

namespace Homework
{
    internal class MyStack<T>
    {
        private T[] _items;
        private int _count;

        public int Count
        {
            get { return _count; }
        }

        public MyStack(int capacity = 8)
        {
            _items = new T[capacity];
            _count = 0;
        }

        public void Push(T item)
        {
            if (_count == _items.Length)
            {
                Resize();
            }
            _items[_count] = item;
            _count++;
        }

        public T Pop()
        {
            if (_count == 0)
            {
                throw new InvalidOperationException("Stack is empty");
            }
            _count--;
            T result = _items[_count];
            _items[_count] = default(T);
            return result;
        }

        public T Peek()
        {
            if (_count == 0)
            {
                throw new InvalidOperationException("Stack is empty");
            }
            return _items[_count - 1];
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