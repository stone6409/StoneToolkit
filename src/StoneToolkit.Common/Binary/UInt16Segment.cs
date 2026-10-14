using System;

namespace StoneToolkit.Common.Binary
{
    public class UInt16Segment : ByteSegmentBase
    {
        public UInt16Segment(bool isLittleEndian = true, string name = null) : base(isLittleEndian, name)
        {
        }

        public UInt16 Value { get; set; }

        public override int Length
        {
            get
            {
                return sizeof(ushort);
            }
        }

        public override byte[] ToByteArray()
        {
            byte[] result = new byte[2];

            if (IsLittleEndian == SystemIsLittleEndian)
            {
                result[0] = (byte)Value;
                result[1] = (byte)(Value >> 8);
            }
            else
            {
                result[0] = (byte)(Value >> 8);
                result[1] = (byte)Value;
            }

            return result;
        }

        public override string ToString()
        {
            if (!string.IsNullOrEmpty(Name))
            {
                return string.Format("{0}: {1:X}", Name, Value);
            }

            return Value.ToString("X");
        }
    }
}
