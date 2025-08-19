/*
<copyright file="BGExcelIdResolverFieldInt.cs" company="Origine">
    Copyright (c) 2018-2021 All Rights Reserved
</copyright>
*/

using System.Globalization;

namespace Origine.BGDatabase.Editor
{
    public class BGExcelIdResolverFieldInt : BGExcelIdResolverFieldA<int>
    {
        public BGExcelIdResolverFieldInt(BGLogger logger, BGFieldInt field) : base(logger, field)
        {
        }

        protected override int Convert(string value)
        {
            return int.Parse(value, CultureInfo.InvariantCulture);
        }
    }
}