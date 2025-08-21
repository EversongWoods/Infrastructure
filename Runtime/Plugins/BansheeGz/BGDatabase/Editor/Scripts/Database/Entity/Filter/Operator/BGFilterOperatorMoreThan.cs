/*
<copyright file="BGFilterOperatorMoreThan.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGFilterOperatorMoreThan : BGFilterOperatorNumericA
    {
        public override string Name => "moreThan";

        protected override bool Compare(int compareResult)
        {
            return compareResult > 0;
        }
    }
}