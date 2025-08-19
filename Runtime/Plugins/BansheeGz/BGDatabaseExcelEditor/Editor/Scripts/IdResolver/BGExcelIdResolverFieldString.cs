/*
<copyright file="BGExcelIdResolverFieldString.cs" company="Origine">
    Copyright (c) 2018-2021 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGExcelIdResolverFieldString : BGExcelIdResolverFieldA<string>
    {
        public BGExcelIdResolverFieldString(BGLogger logger, BGFieldString field) : base(logger, field)
        {
        }

        protected override string Convert(string value)
        {
            return value;
        }
    }
}