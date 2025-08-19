/*
<copyright file="BGCalcCustomNodeProviderGetCurrentGameObject.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public class BGCalcCustomNodeProviderGetCurrentGameObject : BGCalcCustomNodeProviderI
    {
        public IEnumerable<BGCalcUnitDefinition> GetDefinitions(BGCalcGraphViewContext context)
        {
            if (context.ResultCode == null) return null;
            if (context.ContextType != BGCalcGraphTypeEnum.GraphBinder) return null;
            var result = new List<BGCalcUnitDefinition>();

            var definition = BGCalcUnitDefinition.CreateDefinition(typeof(BGCalcUnitGetCurrentGameObject), "Special/Get current GameObject");
            definition.CreateDelegate = () =>
            {
                var unit = new BGCalcUnitGetCurrentGameObject();
                return unit;
            };
            result.Add(definition);

            return result;
        }
    }
}