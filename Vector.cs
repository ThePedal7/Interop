unsafe class Vector<T> : IDisposable, IEnumerable<T> where T : unmanaged
    {
        private T*  _ptr;
        private int _size;
        private int _capacity;

        
        public Vector(int initialCapacity = 4, int initialSize = 0)
        {
            _capacity = initialCapacity;
            _size = initialSize;
            _ptr = (T*)NativeMemory.AllocZeroed((UIntPtr)(_capacity * sizeof(T)));
        }

        public Vector(List<T> list) : this(list.Capacity, list.Count){
            for (int i = 0; i < _size; i++) {
                _ptr[i] = list[i];
            }
        }

        

       

      
        public void Dispose()
        {
            if (_ptr != null) {
             NativeMemory.Free(_ptr);
             _ptr = null;
            }
        }

        

      

        public T this[int index]
        {
            get
            {
                if ((uint)index >= (uint)_size)
                    throw new IndexOutOfRangeException();
                return _ptr[index];
            }
            set
            {
                if ((uint)index >= (uint)_size)
                    throw new IndexOutOfRangeException();
                _ptr[index] = value;
            }
        }

        public void Add(T item)
        {
            if (_size == _capacity)
                Grow();

            _ptr[_size++] = item;
        }

        private void Grow()
        {
            int newCapacity = _capacity * 2;
            _ptr = (T*)NativeMemory.Realloc(_ptr, (UIntPtr)(newCapacity * sizeof(T)));
            _capacity = newCapacity;
        }

        public void RemoveAt(int index) {
            if ((uint)index >= (uint)_size) throw new IndexOutOfRangeException();
            _size--;
            if (index < _size) {
                for (int i = index; i < _size; i++) {
                    if (i + 1 <= _size) {
                     _ptr[i] = _ptr[i + 1];
                        
                    }
                }
            }
        }

        public bool Remove(T item) {
            for (int i = 0; i < _size; i++) {
                if (this[i].Equals(item)) {
                    RemoveAt(i);
                    break;
                }
            }

            return false;
        }

        public IEnumerator<T> GetEnumerator() {
            for (int i = 0; i < _size; i++) {
                yield return this[i];
            }
        }

        IEnumerator IEnumerable.GetEnumerator() {
            return GetEnumerator();
        }
    }
