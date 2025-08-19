/*
<copyright file="BGDnaFieldLocalizationText.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase
{
    public partial class BGDnaFieldLocalizationText : BGDnaFieldLocalizedA<string, BGFieldLocalizedText>
    {
        public BGDnaFieldLocalizationText(BGDnaMeta metaDna, string dnaName, BGDnaMetaLocalization localeDnaMeta) : base(metaDna, dnaName, localeDnaMeta)
        {
        }

        protected override BGField New(BGMetaEntity meta, string addon)
        {
            return new BGFieldLocalizedText(meta, DnaName, meta.Repo.GetMeta<BGMetaLocalization>(LocaleDnaMeta.DnaName));
        }
    }
}