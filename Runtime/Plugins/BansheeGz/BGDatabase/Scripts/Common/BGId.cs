/*
<copyright file="BGId.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using Newtonsoft.Json;

using Origine.BGDatabase;

using System;

namespace Origine
{
    /// <summary>
    /// Id is 16 bytes, based on Guid generation, used to uniquely identify some object 
    /// </summary>
    public struct BGId : IEquatable<BGId>, IComparable<BGId>
    {
        public static readonly BGId Empty = new BGId();

        [JsonProperty]
        private readonly ulong key1;
        [JsonProperty]
        private readonly ulong key2;

        /// <summary>
        /// Generate new id , based on Guid
        /// </summary>
        public static BGId NewId => new BGId(Guid.NewGuid().ToByteArray());

        /// <summary>
        /// Parse string value. If value is not valid returns BGId.Empty
        /// </summary>
        public static BGId Parse(string value)
        {
            if (value == null || value.Length != 22) return Empty;
            try
            {
                return new BGId(value);
            }
            catch
            {
                return Empty;
            }
        }

        /// <summary>
        /// Try to parse string value. return success
        /// </summary>
        public static bool TryParse(string value, out BGId id)
        {
            id = Empty;
            if (value == null || value.Length != 22) return false;
            try
            {
                id = new BGId(value);
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// is id is empty
        /// </summary>
        [JsonIgnore]
        public bool IsEmpty => (key1 | key2) == 0;

        /// <summary>
        /// construct id from 22 symbols Base64-encoded string   
        /// </summary>
        public BGId(string value)
        {
            if (value == null) throw new ArgumentNullException("value");
            if (value.Length != 22) throw new FormatException("Invalid BGID: value should be 22 symbols long, invalid value is inside brackets [" + value + "]");

            try
            {
                var bytes = Convert.FromBase64String(value + "==");
                key1 = (ulong)ToInt64(bytes, 0);
                key2 = (ulong)ToInt64(bytes, 8);
            }
            catch
            {
                throw new FormatException("Invalid BGID: invalid value is inside brackets [" + value + "]");
            }
        }

        /// <summary>
        /// construct id from 16 bytes   
        /// </summary>
        public BGId(byte[] value)
        {
            if (value == null) throw new ArgumentNullException("value");
            if (value.Length != 16) throw new FormatException("Invalid BGID: value should be 16 bytes long");

            key1 = (ulong)ToInt64(value, 0);
            key2 = (ulong)ToInt64(value, 8);
        }

        /// <summary>
        /// construct id using byte array data at specified index  
        /// </summary>
        public BGId(byte[] value, int startIndex)
        {
            if (value == null) throw new ArgumentNullException("value");
            key1 = (ulong)ToInt64(value, startIndex);
            key2 = (ulong)ToInt64(value, startIndex + 8);
        }

        /// <summary>
        /// construct id using 2 ulong values  
        /// </summary>
        public BGId(ulong key1, ulong key2)
        {
            this.key1 = key1;
            this.key2 = key2;
        }

        /// <summary>
        /// construct id using 2 long values  
        /// </summary>
        public BGId(long key1, long key2)
        {
            this.key1 = (ulong)key1;
            this.key2 = (ulong)key2;
        }

        //from byte array to long 
        private static long ToInt64(byte[] value, int offset)
        {
            if (offset > value.Length - 8) throw new FormatException("start index more than value.Length -8" + offset + ">=" + value.Length);

            return (long)(uint)((int)value[offset] | ((int)value[offset + 1] << 8) | ((int)value[offset + 2] << 16) | ((int)value[offset + 3] << 24))
                   | ((long)((int)value[offset + 4] | ((int)value[offset + 5] << 8) | ((int)value[offset + 6] << 16) | ((int)value[offset + 7] << 24)) << 32);
        }

        /// <inheritdoc />
        public override bool Equals(object obj) => obj is BGId id && Equals(id);

        /// <inheritdoc />
        public bool Equals(BGId other) => key1 == other.key1 && key2 == other.key2;

        /// <inheritdoc />
        public override int GetHashCode() => (int)key1 ^ (int)(key1 >> 32) ^ (int)key2 ^ (int)(key2 >> 32);

        public static bool operator ==(BGId a, BGId b) => a.key1 == b.key1 && a.key2 == b.key2;

        public static bool operator !=(BGId a, BGId b) => !(a == b);

        public static implicit operator string(BGId value) => value.ToString();

        public static implicit operator BGId(string value) => Parse(value);

        public static implicit operator BGWithId(BGId value) => BGWithId.Get(value);

        public static implicit operator BGId(BGWithId value) => value.Id;

        /// <summary>
        /// Convert id to 22 symbols Base64-encoded string  
        /// </summary>
        public override string ToString() => Convert.ToBase64String(ToByteArray()).Substring(0, 22);

        /// <summary>
        /// Serilize id value to byte array 
        /// </summary>
        public byte[] ToByteArray()
        {
            var result = new byte[16];
            ToBytes(result, 0, key1);
            ToBytes(result, 8, key2);
            return result;
        }

        /// <summary>
        /// Serialize id value to byte array at specified coordinates
        /// </summary>
        public void ToByteArray(byte[] result, int start)
        {
            ToBytes(result, start, key1);
            ToBytes(result, start + 8, key2);
        }

        /// <summary>
        /// Serialize id value to 2 ulong values 
        /// </summary>
        public void ToULongKeys(out ulong key1, out ulong key2)
        {
            key1 = this.key1;
            key2 = this.key2;
        }

        /// <summary>
        /// Serialize id value to 2 long values 
        /// </summary>
        public void ToLongKeys(out long key1, out long key2)
        {
            key1 = (long)this.key1;
            key2 = (long)this.key2;
        }

        /// <summary>
        /// Serialize ulong value to byte array at specified coordinates
        /// </summary>
        /// <param name="result"></param>
        /// <param name="offset"></param>
        /// <param name="data"></param>
        private static void ToBytes(byte[] result, int offset, ulong data)
        {
            result[offset] = (byte)data;
            result[offset + 1] = (byte)(data >> 8);
            result[offset + 2] = (byte)(data >> 16);
            result[offset + 3] = (byte)(data >> 24);
            result[offset + 4] = (byte)(data >> 32);
            result[offset + 5] = (byte)(data >> 40);
            result[offset + 6] = (byte)(data >> 48);
            result[offset + 7] = (byte)(data >> 56);
        }

        public int CompareTo(BGId other)
        {
            other.ToULongKeys(out var k1, out var k2);
            if (key1 == k1)
                return key2 == k2 ? 0 : GetResult(key2, k2);
            else
                return GetResult(key1, k1);
        }

        private int GetResult(ulong me, ulong them) => (me < them) ? -1 : 1;
    }
}