using System;

namespace DominJgon.Utils
{
    public class CircularBuffer<T>
    {
        private T[] _buffer;
        private int _capacity;
        private int _pointer;
        private bool _looped;

        public CircularBuffer(int capacity)
        {
            _capacity = capacity;
            _buffer = new T[capacity];
        }

        public void Clear()
        {
            _pointer = 0;
            Array.Clear(_buffer, 0, _capacity);
            _looped = false;
        }

        public void Push(T item)
        {
            _buffer[_pointer] = item;
            
            if (++_pointer < _capacity) 
                return;
            
            _pointer = 0;
            _looped = true;
        }
        
        public T[] GetRawBuffer() => _buffer;

        /// <summary>
        /// Returns current buffer, returns true if buffer is fully filled - used for fps counter
        /// </summary>
        public bool GetBuffer(out T[] buffer)
        {
            if (_looped)
            {
                buffer = _buffer;
                return true;
            }

            buffer = new T[_pointer];
            for (int index = 0; index < _pointer; ++index)
                buffer[index] = _buffer[index];
            
            return false;
        }
    }
}