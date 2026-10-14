namespace StoneToolkit.Common.Binary
{
    public class ByteSegment : ByteSegmentBase
    {
        public ByteSegment(string name = null) : base(name)
        {
        }

        public byte Value { get; set; }

        public override int Length
        {
            get
            {
                return sizeof(byte);
            }
        }

        public override byte[] ToByteArray()
        {
            return new byte[] { Value };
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
