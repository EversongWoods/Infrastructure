/*
<copyright file="BGDnaDescriptor.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase
{
    /// <summary>
    /// Basic class describing some dna object
    /// </summary>
    public partial class BGDnaDescriptor
    {
        public readonly string DnaName;

        protected BGDnaDescriptor(string dnaName)
        {
            if (string.IsNullOrEmpty(dnaName)) throw new BGException("Name can not be null");
            DnaName = dnaName;
        }

        public override string ToString()
        {
            return DnaName;
        }
    }
}