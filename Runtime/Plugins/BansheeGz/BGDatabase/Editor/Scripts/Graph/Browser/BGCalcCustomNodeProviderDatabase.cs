/*
<copyright file="BGCalcCustomNodeProviderDatabase.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public class BGCalcCustomNodeProviderDatabase : BGCalcCustomNodeProviderI
    {
        public IEnumerable<BGCalcUnitDefinition> GetDefinitions(BGCalcGraphViewContext context)
        {
            var graph = context.Graph;
            var result = new List<BGCalcUnitDefinition>();
            BGRepo.I.ForEachMeta(meta =>
            {
                ToDefinitions(result, meta, graph, context);
            });

            if (context.ContextType == BGCalcGraphTypeEnum.Action)
            {
                result.Add(BGCalcUnitDefinition.CreateDefinition(typeof(BGCalcUnitCellSetValue), "Database/Generic/cell/Cell set value"));
                result.Add(BGCalcUnitDefinition.CreateDefinition(typeof(BGCalcUnitCellSetValue2), "Database/Generic/cell/Cell set value2"));
                result.Add(BGCalcUnitDefinition.CreateDefinition(typeof(BGCalcUnitCreateEntity), "Database/Generic/entity/New entity"));
                result.Add(BGCalcUnitDefinition.CreateDefinition(typeof(BGCalcUnitDeleteEntity), "Database/Generic/entity/Delete entity"));
            }

            return result;
        }

        private static void ToDefinitions(List<BGCalcUnitDefinition> result, BGMetaEntity meta, BGCalcGraph calcGraph, BGCalcGraphViewContext context)
        {
            //get
            var definition = BGCalcUnitDefinition.CreateDefinition(typeof(BGCalcUnitDbGet), $"Database/Meta [{meta.Name}]/Get [{meta.Name}]");
            definition.CreateDelegate = () =>
            {
                var unit = new BGCalcUnitDbGet();
                unit.Init(meta.Id);
                return unit;
            };
            result.Add(definition);

            //set
            if (context.ContextType == BGCalcGraphTypeEnum.Action)
            {
                definition = BGCalcUnitDefinition.CreateDefinition(typeof(BGCalcUnitDbSet), $"Database/Meta [{meta.Name}]/Set [{meta.Name}]");
                definition.CreateDelegate = () =>
                {
                    var unit = new BGCalcUnitDbSet();
                    unit.Init(meta.Id);
                    return unit;
                };
                result.Add(definition);
            }


            //count
            definition = BGCalcUnitDefinition.CreateDefinition(typeof(BGCalcUnitDbCount), $"Database/Meta [{meta.Name}]/Count [{meta.Name}]");
            definition.CreateDelegate = () =>
            {
                var unit = new BGCalcUnitDbCount();
                unit.Init(meta.Id);
                return unit;
            };
            result.Add(definition);
        }
    }
}