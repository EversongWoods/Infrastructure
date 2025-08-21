/*
<copyright file="BGUtilForTest.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase
{
    public static class BGUtilForTest
    {
        public enum TestEnumInt
        {
            first = 0,
            second = -1000000000,
            third = -2000000000,
            forth = -2147483648,
            fifth = 1000000000,
            sixth = 2000000000,
            seventh = 2147483647
        }

        public enum TestEnumShort : short
        {
            first = 0,
            second = -16000,
            third = -32000,
            forth = -32768,
            fifth = 16000,
            sixth = 32000,
            seventh = 32767
        }

        public enum TestEnumByte : byte
        {
            first = 0,
            second = 1,
            third = 127,
            forth = 200,
            fifth = 255
        }
        [Flags]
        public enum TestEnumIntFlags
        {
            zero = 0, 
            one = 1,
            two = 2,
            four = 4,
            eight = 8,
            sixteen = 16
        }
    }
}