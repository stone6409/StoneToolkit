using System.Text;

namespace StoneToolkit.Common.Binary
{
    public class ByteArraySegment : ByteSegmentBase
    {
        public ByteArraySegment(string name = null) : base(name)
        {
        }

        public byte[] Value { get; set; }

        public override int Length
        {
            get
            {
                return sizeof(byte) * Value.Length;
            }
        }

        public override byte[] ToByteArray()
        {
            return Value;
        }

        public override string ToString()
        {
            StringBuilder stringBuilder = new StringBuilder();

            if (!string.IsNullOrEmpty(Name))
            {
                stringBuilder.Append(string.Format("{0}:", Name));
            }

            foreach (byte b in Value)
            {
                if (stringBuilder.Length > 0)
                {
                    stringBuilder.Append(" ");
                }
                stringBuilder.Append(b.ToString("X"));
            }

            return stringBuilder.ToString();
        }
    }
}
