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
        public BGExcelIdResolverFieldInt(BGLogger logger, BGField<int> field) : base(logger, field)
        {
        }
        protected override int Convert(string value) => int.Parse(value, CultureInfo.InvariantCulture);
    }
}