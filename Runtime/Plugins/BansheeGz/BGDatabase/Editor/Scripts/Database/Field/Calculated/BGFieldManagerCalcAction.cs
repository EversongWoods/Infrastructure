/*
<copyright file="BGFieldManagerCalcAction.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGFieldManagerCalcAction : BGFieldManagerCalcA<BGFieldCalcActionValue>
    {
        protected override BGCalcGraphTypeEnum ContextType => BGCalcGraphTypeEnum.Action;
    }
}