/*
<copyright file="BGBinaryResourceA.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public abstract class BGBinaryResourceA
    {
        private readonly int offset;
        private readonly int length;

        protected abstract byte[] Data { get; }

        public int Offset => offset;

        public int Length => length;

        public BGBinaryResourceA(int offset, int length)
        {
            this.offset = offset;
            this.length = length;
        }
    }
}