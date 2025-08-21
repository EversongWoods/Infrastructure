/*
<copyright file="BGBinaryBulkRequestClass.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase
{
    public class BGBinaryBulkRequestClass
    {
        public readonly byte[] Array;
        public readonly CellRequest[] CellRequests;
        public readonly Action<Exception> OnError;

        public BGBinaryBulkRequestClass(byte[] array, CellRequest[] cellRequests, Action<Exception> onError)
        {
            Array = array;
            CellRequests = cellRequests;
            OnError = onError;
        }

        public class CellRequest
        {
            public readonly int EntityIndex;
            public readonly int Offset;
            public readonly int Count;

            public CellRequest(int entityIndex, int offset, int count)
            {
                EntityIndex = entityIndex;
                Offset = offset;
                Count = count;
            }
            public override string ToString() => Offset +": " + Count;
        }
    }
}