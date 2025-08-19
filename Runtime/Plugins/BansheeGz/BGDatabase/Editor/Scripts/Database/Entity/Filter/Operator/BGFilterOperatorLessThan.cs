/*
<copyright file="BGFilterOperatorLessThan.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGFilterOperatorLessThan : BGFilterOperatorNumericA
    {
        public override string Name => "lessThan";

        protected override bool Compare(int compareResult)
        {
            return compareResult < 0;
        }
    }
}