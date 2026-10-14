using System;

namespace StoneToolkit.Common.Binary
{
    public abstract class ByteSegmentBase
    {
        private static readonly bool _systemIsLittleEndian = BitConverter.IsLittleEndian;

        public static bool SystemIsLittleEndian
        {
            get
            {
                return _systemIsLittleEndian;
            }
        }

        public ByteSegmentBase(string name = null)
        {
            Name = name;
        }

        public ByteSegmentBase(bool isLittleEndian = true, string name = null)
        {
            IsLittleEndian = isLittleEndian;
            Name = name;
        }

        public ByteSegmentCollection Segments { get; set; }

        public bool IsLittleEndian { get; private set; } = true;

        public string Name { get; private set; }

        public abstract int Length { get; }

        public int Offset
        {
            get
            {
                return Segments.GetSegmentOffset(this);
            }
        }

        public abstract byte[] ToByteArray();

        [Obsolete("Use Segments instead.")]
        public ByteSegmentCollection Segements
        {
            get
            {
                return Segments;
            }
            set
            {
                Segments = value;
            }
        }
    }
}
