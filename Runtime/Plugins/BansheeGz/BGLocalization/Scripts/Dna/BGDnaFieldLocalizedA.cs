/*
<copyright file="BGDnaFieldLocalizedA.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase
{
    public abstract partial class BGDnaFieldLocalizedA<T, TF> : BGDnaCreatableField<T, TF> where TF : BGField<T>
    {
        protected readonly BGDnaMetaLocalization LocaleDnaMeta;

        public BGDnaFieldLocalizedA(BGDnaMeta metaDna, string dnaName, BGDnaMetaLocalization localeDnaMeta) : base(metaDna, dnaName)
        {
            LocaleDnaMeta = localeDnaMeta;
        }
    }
}