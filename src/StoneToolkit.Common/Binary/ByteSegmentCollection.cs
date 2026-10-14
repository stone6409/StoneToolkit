using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace StoneToolkit.Common.Binary
{
    public class ByteSegmentCollection : IList<ByteSegmentBase>, IList
    {
        private List<ByteSegmentBase> _collection;

        public ByteSegmentCollection()
        {
            _collection = new List<ByteSegmentBase>();
        }

        private Dictionary<string, ByteSegmentBase> _dictionary;

        private Dictionary<string, ByteSegmentBase> Dictionary
        {
            get
            {
                if (_dictionary == null)
                {
                    _dictionary = new Dictionary<string, ByteSegmentBase>();
                }

                return _dictionary;
            }
        }

        public ByteSegmentBase this[int index]
        {
            get
            {
                return _collection[index];
            }
            set
            {
                throw new NotImplementedException();
            }
        }

        object IList.this[int index]
        {
            get
            {
                return _collection[index];
            }
            set
            {
                throw new NotImplementedException();
            }
        }

        public ByteSegmentBase this[string name]
        {
            get
            {
                ByteSegmentBase value;
                Dictionary.TryGetValue(name, out value);

                return value;
            }
        }

        public bool IsReadOnly => throw new NotImplementedException();

        public bool IsFixedSize => throw new NotImplementedException();

        public int Count
        {
            get
            {
                return _collection.Count;
            }
        }

        public object SyncRoot => throw new NotImplementedException();

        public bool IsSynchronized => throw new NotImplementedException();

        public void Add(ByteSegmentBase value)
        {
            AddHelper(value);
        }

        public int Add(object value)
        {
            return AddHelper(Cast(value));
        }

        public void Clear()
        {
            _collection.Clear();
            Dictionary.Clear();
        }

        public bool Contains(object value)
        {
            return _collection.Contains(Cast(value));
        }

        public bool Contains(ByteSegmentBase value)
        {
            return _collection.Contains(value);
        }

        public void CopyTo(Array array, int index)
        {
            if (array == null)
            {
                throw new ArgumentNullException("array");
            }

            if (index < 0 || (index + _collection.Count) > array.Length)
            {
                throw new ArgumentOutOfRangeException("index");
            }

            if (array.Rank != 1)
            {
                throw new ArgumentException();
            }

            try
            {
                int count = _collection.Count;
                for (int i = 0; i < count; i++)
                {
                    array.SetValue(_collection[i], index + i);
                }
            }
            catch
            {
                throw new ArgumentException();
            }
        }

        public void CopyTo(ByteSegmentBase[] array, int index)
        {
            if (array == null)
            {
                throw new ArgumentNullException("array");
            }

            _collection.CopyTo(array, index);
        }

        public IEnumerator GetEnumerator()
        {
            return _collection.GetEnumerator();
        }

        IEnumerator<ByteSegmentBase> IEnumerable<ByteSegmentBase>.GetEnumerator()
        {
            return _collection.GetEnumerator();
        }

        public int IndexOf(object value)
        {
            return _collection.IndexOf(value as ByteSegmentBase);
        }

        public int IndexOf(ByteSegmentBase value)
        {
            return _collection.IndexOf(value);
        }

        public void Insert(int index, object value)
        {
            InsertHelper(index, Cast(value));
        }

        public void Insert(int index, ByteSegmentBase value)
        {
            InsertHelper(index, value);
        }

        public void Remove(object value)
        {
            Remove(value as ByteSegmentBase);
        }

        public bool Remove(ByteSegmentBase value)
        {
            value.Segments = null;

            _collection.Remove(value);

            if (!string.IsNullOrEmpty(value.Name))
            {
                Dictionary.Remove(value.Name);
            }

            return true;
        }

        public void RemoveAt(int index)
        {
            ByteSegmentBase value = _collection[index];

            value.Segments = null;

            _collection.RemoveAt(index);

            if (!string.IsNullOrEmpty(value.Name))
            {
                Dictionary.Remove(value.Name);
            }
        }

        private int AddHelper(ByteSegmentBase value)
        {
            if (value == null)
            {
                throw new ArgumentNullException("value");
            }

            value.Segments = this;

            int index = _collection.Count;
            _collection.Add(value);

            if (!string.IsNullOrEmpty(value.Name))
            {
                if (Dictionary.ContainsKey(value.Name))
                {
                    throw new ArgumentException();
                }

                Dictionary.Add(value.Name, value);
            }

            return index;
        }

        private void InsertHelper(int index, ByteSegmentBase value)
        {
            if (value == null)
            {
                throw new ArgumentNullException("value");
            }

            value.Segments = this;

            _collection.Insert(index, value);

            if (!string.IsNullOrEmpty(value.Name))
            {
                if (Dictionary.ContainsKey(value.Name))
                {
                    throw new ArgumentException();
                }

                Dictionary.Add(value.Name, value);
            }
        }

        private ByteSegmentBase Cast(object value)
        {
            if (value == null)
            {
                throw new ArgumentNullException("value");
            }

            if (!(value is ByteSegmentBase))
            {
                throw new ArgumentException();
            }

            return (ByteSegmentBase)value;
        }

        public int Length
        {
            get
            {
                int length = 0;
                foreach (ByteSegmentBase segment in this)
                {
                    length += segment.Length;
                }

                return length;
            }
        }

        public int GetSegmentOffset(ByteSegmentBase segment)
        {
            int length = 0;
            foreach (ByteSegmentBase segment1 in this)
            {
                if (segment1 == segment)
                {
                    break;
                }

                length += segment.Length;
            }

            return length;
        }

        [Obsolete("Use GetSegmentOffset instead.")]
        public int GetSegementOffset(ByteSegmentBase segment)
        {
            return GetSegmentOffset(segment);
        }

        public Byte[] ToByteArray()
        {
            byte[] result = new byte[Length];

            int offset = 0;
            foreach (ByteSegmentBase segment in this)
            {
                byte[] bytes = segment.ToByteArray();
                int length = bytes.Length;
                Array.Copy(bytes, 0, result, offset, length);
                offset += length;
            }

            return result;
        }

        public override string ToString()
        {
            StringBuilder stringBuilder = new StringBuilder();
            foreach (ByteSegmentBase segment in this)
            {
                if (stringBuilder.Length > 0)
                {
                    stringBuilder.Append(", ");
                }

                stringBuilder.Append(segment.ToString());
            }

            return stringBuilder.ToString();
        }
    }
}
