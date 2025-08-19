/*
<copyright file="BGDnaMetaRow.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase
{
    /// <summary>
    /// Creatable row meta DNA
    /// </summary>
    public partial class BGDnaMetaRow : BGDnaMetaCreatable<BGMetaRow>
    {
        public BGDnaMetaRow(BGDna dna, string dnaName) : base(dna, dnaName)
        {
        }
    }
}