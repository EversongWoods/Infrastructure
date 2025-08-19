/*
<copyright file="BGFieldManagerCalcList.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System.Collections;

namespace Origine.BGDatabase.Editor
{
    public class BGFieldManagerCalcList : BGFieldManagerCalcA<IList>
    {
        protected override string GetValueText(IList calculatedValue)
        {
            if (calculatedValue == null || calculatedValue.Count == 0) return "[None]";
            var result = "";
            foreach (var item in calculatedValue)
            {
                if (result.Length != 0) result += "|";
                if (item == null) result += "[null]";
                else result += item.ToString();
            }
            return result;
        }
    }
}