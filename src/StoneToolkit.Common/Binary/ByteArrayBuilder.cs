using System;

namespace StoneToolkit.Common.Binary
{
    public class ByteArrayBuilder
    {
        private ByteSegmentCollection _segments;

        public ByteSegmentCollection Segments
        {
            get
            {
                if (_segments == null)
                {
                    _segments = new ByteSegmentCollection();
                }

                return _segments;
            }
        }

        [Obsolete("Use Segments instead.")]
        public ByteSegmentCollection Segements
        {
            get
            {
                return Segments;
            }
        }

        public ByteSegment Append(byte value, string name = null)
        {
            ByteSegment segment = new ByteSegment(name);
            segment.Value = value;
            Segments.Add(segment);

            return segment;
        }

        public UInt16Segment Append(ushort value, bool isLittleEndian = true, string name = null)
        {
            UInt16Segment segment = new UInt16Segment(isLittleEndian, name);
            segment.Value = value;
            Segments.Add(segment);

            return segment;
        }

        public ByteArraySegment Append(byte[] value, string name = null)
        {
            ByteArraySegment segment = new ByteArraySegment(name);
            segment.Value = value;
            Segments.Add(segment);

            return segment;
        }

        public UInt16ArraySegment Append(ushort[] value, string name = null)
        {
            UInt16ArraySegment segment = new UInt16ArraySegment(name);
            segment.Value = value;
            Segments.Add(segment);

            return segment;
        }

        public ByteSegmentBase GetSegment(string name)
        {
            return Segments[name];
        }

        [Obsolete("Use GetSegment instead.")]
        public ByteSegmentBase GetSegement(string name)
        {
            return GetSegment(name);
        }

        public int Length
        {
            get
            {
                return Segments.Length;
            }
        }

        public Byte[] ToByteArray()
        {
            return Segments.ToByteArray();
        }

        public override string ToString()
        {
            return Segments.ToString();
        }
    }
}
