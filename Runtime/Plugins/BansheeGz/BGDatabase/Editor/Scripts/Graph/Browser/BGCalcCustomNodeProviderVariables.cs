/*
<copyright file="BGCalcCustomNodeProviderVariables.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public class BGCalcCustomNodeProviderVariables : BGCalcCustomNodeProviderI
    {
        public IEnumerable<BGCalcUnitDefinition> GetDefinitions(BGCalcGraphViewContext context)
        {
            var graph = context.Graph;
            var vars = graph?.GetVars();
            if (vars == null) return null;
            var variables = vars.Variables;
            if (variables.Count == 0) return null;
            var result = new List<BGCalcUnitDefinition>();
            foreach (var variable in variables)
            {
                var definition = BGCalcUnitDefinition.CreateDefinition(typeof(BGCalcUnitGetVar), "Variables/Get [" + variable.Name + "] [" + variable.TypeCode.Name + "]");
                definition.CreateDelegate = () =>
                {
                    var unitGetVar = new BGCalcUnitGetVar();
                    unitGetVar.Init(variable.Id, variable.TypeCode);
                    return unitGetVar;
                };
                result.Add(definition);

                definition = BGCalcUnitDefinition.CreateDefinition(typeof(BGCalcUnitSetVar), "Variables/Set [" + variable.Name + "] [" + variable.TypeCode.Name + "]");
                definition.CreateDelegate = () =>
                {
                    var unitGetVar = new BGCalcUnitSetVar();
                    unitGetVar.Init(variable.Id, variable.TypeCode);
                    return unitGetVar;
                };
                result.Add(definition);
            }

            return result;
        }
    }
}