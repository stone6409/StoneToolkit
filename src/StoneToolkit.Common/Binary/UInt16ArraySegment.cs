using System;
using System.Text;

namespace StoneToolkit.Common.Binary
{
    public class UInt16ArraySegment : ByteSegmentBase
    {
        public UInt16ArraySegment(string name = null) : base(name)
        {
        }

        public UInt16[] Value { get; set; }

        public override int Length
        {
            get
            {
                return sizeof(UInt16) * Value.Length;
            }
        }

        public override byte[] ToByteArray()
        {
            int length = Value.Length;
            byte[] result = new byte[length * 2];

            if (IsLittleEndian == SystemIsLittleEndian)
            {
                for (int i = 0, j = 0; i < length; i++, j += 2)
                {
                    result[j] = (byte)Value[i];
                    result[j + 1] = (byte)(Value[i] >> 8);
                }
            }
            else
            {
                for (int i = 0, j = 0; i < length; i++, j += 2)
                {
                    result[j] = (byte)(Value[i] >> 8);
                    result[j + 1] = (byte)Value[i];
                }
            }

            return result;
        }

        public override string ToString()
        {
            StringBuilder stringBuilder = new StringBuilder();

            if (!string.IsNullOrEmpty(Name))
            {
                stringBuilder.Append(string.Format("{0}:", Name));
            }

            foreach (ushort us in Value)
            {
                if (stringBuilder.Length > 0)
                {
                    stringBuilder.Append(" ");
                }
                stringBuilder.Append(us.ToString("X"));
            }

            return stringBuilder.ToString();
        }
    }
}
