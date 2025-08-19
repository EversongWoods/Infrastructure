using Origine.BGDatabase;

using System;
using System.Text;

namespace Origine.LiteDB
{
    public class ByteWriter
    {
        private byte[] _buffer;
        private int _pos;

        public byte[] Buffer { get { return _buffer; } }

        public int Position { get { return _pos; } set { _pos = value; } }

        public ByteWriter()
        {
            _buffer = null;
            _pos = 0;
        }

        public ByteWriter(int length)
        {
            _buffer = new byte[length];
            _pos = 0;
        }

        public ByteWriter(byte[] buffer)
        {
            _buffer = buffer;
            _pos = 0;
        }

        public ByteWriter(ArraySegment<byte> buffer)
        {
            _buffer = buffer.Array;
            _pos = buffer.Offset;
        }

        public void Clear()
        {
            _buffer = null;
            _pos = 0;
        }

        public void Reset(byte[] buffer)
        {
            _buffer = buffer;
            _pos = 0;
        }

        public void Reset(ArraySegment<byte> buffer)
        {
            _buffer = buffer.Array;
            _pos = buffer.Offset;
        }

        public void Skip(int length)
        {
            _pos += length;
        }

        #region Native data types

        public void Write(byte value)
        {
            _buffer[_pos] = value;

            _pos++;
        }

        public void Write(bool value)
        {
            _buffer[_pos] = value ? (byte)1 : (byte)0;

            _pos++;
        }

        public void Write(ushort value)
        {
            var pi = BitConverter.GetBytes(value);

            _buffer[_pos + 0] = pi[0];
            _buffer[_pos + 1] = pi[1];

            _pos += 2;
        }

        public void Write(uint value)
        {
            var pi = BitConverter.GetBytes(value);

            _buffer[_pos + 0] = pi[0];
            _buffer[_pos + 1] = pi[1];
            _buffer[_pos + 2] = pi[2];
            _buffer[_pos + 3] = pi[3];

            _pos += 4;
        }

        public void Write(ulong value)
        {
            var pi = BitConverter.GetBytes(value);

            _buffer[_pos + 0] = pi[0];
            _buffer[_pos + 1] = pi[1];
            _buffer[_pos + 2] = pi[2];
            _buffer[_pos + 3] = pi[3];
            _buffer[_pos + 4] = pi[4];
            _buffer[_pos + 5] = pi[5];
            _buffer[_pos + 6] = pi[6];
            _buffer[_pos + 7] = pi[7];

            _pos += 8;
        }

        public void Write(short value)
        {
            var pi = BitConverter.GetBytes(value);

            _buffer[_pos + 0] = pi[0];
            _buffer[_pos + 1] = pi[1];

            _pos += 2;
        }

        public void Write(int value)
        {
            var pi = BitConverter.GetBytes(value);

            _buffer[_pos + 0] = pi[0];
            _buffer[_pos + 1] = pi[1];
            _buffer[_pos + 2] = pi[2];
            _buffer[_pos + 3] = pi[3];

            _pos += 4;
        }

        public void Write(long value)
        {
            var pi = BitConverter.GetBytes(value);

            _buffer[_pos + 0] = pi[0];
            _buffer[_pos + 1] = pi[1];
            _buffer[_pos + 2] = pi[2];
            _buffer[_pos + 3] = pi[3];
            _buffer[_pos + 4] = pi[4];
            _buffer[_pos + 5] = pi[5];
            _buffer[_pos + 6] = pi[6];
            _buffer[_pos + 7] = pi[7];

            _pos += 8;
        }

        public void Write(float value)
        {
            var pi = BitConverter.GetBytes(value);

            _buffer[_pos + 0] = pi[0];
            _buffer[_pos + 1] = pi[1];
            _buffer[_pos + 2] = pi[2];
            _buffer[_pos + 3] = pi[3];

            _pos += 4;
        }

        public void Write(double value)
        {
            var pi = BitConverter.GetBytes(value);

            _buffer[_pos + 0] = pi[0];
            _buffer[_pos + 1] = pi[1];
            _buffer[_pos + 2] = pi[2];
            _buffer[_pos + 3] = pi[3];
            _buffer[_pos + 4] = pi[4];
            _buffer[_pos + 5] = pi[5];
            _buffer[_pos + 6] = pi[6];
            _buffer[_pos + 7] = pi[7];

            _pos += 8;
        }

        public void Write(decimal value)
        {
            var array = decimal.GetBits(value);

            Write(array[0]);
            Write(array[1]);
            Write(array[2]);
            Write(array[3]);
        }

        public void Write(byte[] value)
        {
            System.Buffer.BlockCopy(value, 0, _buffer, _pos, value.Length);

            _pos += value.Length;
        }

        #endregion

        #region Extended types

        public void Write(string value)
        {
            var bytes = Encoding.UTF8.GetBytes(value);
            Write(bytes.Length);
            Write(bytes);
        }

        public void Write(string value, int length)
        {
            var bytes = Encoding.UTF8.GetBytes(value);
            if (bytes.Length != length) throw new ArgumentException("Invalid string length");
            Write(bytes);
        }

        public void Write(DateTime value)
        {
            Write(value.ToUniversalTime().Ticks);
        }

        public void Write(Guid value)
        {
            Write(value.ToByteArray());
        }

        public void Write(BGId value)
        {
            Write(value.ToByteArray());
        }

        public void Write(ObjectId value)
        {
            Write(value.ToByteArray());
        }

        internal void Write(PageAddress value)
        {
            Write(value.PageID);
            Write(value.Index);
        }

        public void WriteBsonValue(BsonValue value, ushort length)
        {
            Write((byte)value.Type);

            switch (value.Type)
            {
                case BsonType.Null:
                case BsonType.MinValue:
                case BsonType.MaxValue:
                    break;

                case BsonType.Int32: Write((int)value.RawValue); break;
                case BsonType.Int64: Write((long)value.RawValue); break;
                case BsonType.Double: Write((double)value.RawValue); break;
                case BsonType.Decimal: Write((decimal)value.RawValue); break;

                case BsonType.String: Write((string)value.RawValue, length); break;

                case BsonType.Document: BsonWriter.WriteDocument(this, value.AsDocument); break;
                case BsonType.Array: BsonWriter.WriteArray(this, value.AsArray); break;

                case BsonType.Binary: Write((byte[])value.RawValue); break;
                case BsonType.ObjectId: Write((ObjectId)value.RawValue); break;
                case BsonType.Guid: Write((Guid)value.RawValue); break;
                case BsonType.BGId: Write((BGId)value.RawValue); break;

                case BsonType.Boolean: Write((bool)value.RawValue); break;
                case BsonType.DateTime: Write((DateTime)value.RawValue); break;

                default: throw new NotImplementedException();
            }
        }

        #endregion
    }
}