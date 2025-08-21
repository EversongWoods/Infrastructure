/*
<copyright file="BGCalcUnitDefinition.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public class BGCalcUnitDefinition
    {
        private static List<BGCalcUnitDefinition> allUnitTypes;
        private static readonly Dictionary<string, BGCalcUnitDefinition> type2Definition = new Dictionary<string, BGCalcUnitDefinition>();

        public static List<BGCalcUnitDefinition> AllUnitTypes
        {
            get
            {
                if (allUnitTypes != null) return new List<BGCalcUnitDefinition>(allUnitTypes);
                allUnitTypes = new List<BGCalcUnitDefinition>();
                var allImplementations = BGUtil.GetAllImplementations(typeof(BGCalcUnitI));
                foreach (var type in allImplementations)
                {
                    var definition = GetDefinition(type);
                    if (definition == null) continue;
                    allUnitTypes.Add(definition);
                }

                return new List<BGCalcUnitDefinition>(allUnitTypes);
            }
        }

        private static BGCalcUnitDefinition GetDefinition(Type type)
        {
            var attribute = BGUtil.GetAttribute<BGCalcUnitDefinitionAttribute>(type);
            //no attribute- can not add to the browser
            if (attribute == null || attribute.hidden) return null;

            var result = new BGCalcUnitDefinition(type, attribute.name);
            return result;
        }

        /*
        public static BGCalcUnitI Create(Type type)
        {
            if (type == null) throw new Exception($"Can not create a unit: type is null!");
            var typeName = type.AssemblyQualifiedName;
            if (type2Definition.TryGetValue(typeName, out var definition)) return definition.Create();
            
            definition = GetDefinition(type);
            type2Definition[typeName] = definition ?? throw new Exception($"Can not create a unit: Can not get definition for type {type.FullName}!" +
                                                                          $" Reason: missing or hidden BGCalcUnitDefinitionAttribute attribute");
            return definition.Create();
        }
        public static BGCalcUnitI Create(string typeName)
        {
            if (type2Definition.TryGetValue(typeName, out var definition)) return definition.Create();
            var type = BGUtil.GetType(typeName);
            if (type == null) throw new Exception($"Can not create a unit: type {typeName} can not be found!");
            return Create(type);
        }
        */

        private readonly Type unitType;

        private readonly string unitPath;

        // private BGCalcUnitI templateUnit;
        public Func<BGCalcUnitI> CreateDelegate;
        public Type UnitType => unitType;

        public string UnitPath => unitPath;

        public string UnitName
        {
            get
            {
                var lastIndex = unitPath.LastIndexOf('/');
                if (lastIndex == -1) return null;
                return unitPath.Substring(lastIndex + 1, unitPath.Length - lastIndex - 1);
            }
        }

        public string Folder
        {
            get
            {
                var lastIndex = unitPath.LastIndexOf('/');
                if (lastIndex == -1) return null;
                return unitPath.Substring(0, lastIndex - 1);
            }
        }

        private BGCalcUnitDefinition(Type unitType, string unitPath)
        {
            if (string.IsNullOrEmpty(unitPath)) throw new Exception("Unit name can not be null!");
            this.unitType = unitType ?? throw new Exception("Unit type can not be null!");
            this.unitPath = unitPath;
        }

        public BGCalcUnitI Create()
        {
            if (CreateDelegate != null) return CreateDelegate();
            
            var unitI = (BGCalcUnitI)Activator.CreateInstance(unitType);
            if(unitI is BGCalcUnitInitializable unitWithInit) unitWithInit.Init();
            return unitI;
        }

        public override string ToString() => UnitPath;

        public static BGCalcUnitDefinition CreateDefinition(Type unitType, string unitPath) => new BGCalcUnitDefinition(unitType, unitPath);
    }
}