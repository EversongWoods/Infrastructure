/*
<copyright file="BGFilterFunctionGroup.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    [Obfuscation(Exclude = true, ApplyToMembers = true)]
    [Serializable]
    public partial class BGFilterFunctionGroup : BGFilterFunctionA
    {
        [SerializeField] private bool or;

        public bool Or
        {
            get => or;
            set
            {
                if (or == value) return;
                or = value;
            }
        }

        //do not make read only!
        [SerializeField] private List<BGFilterFunctionGroup> functionGroups = new List<BGFilterFunctionGroup>();

        //do not make read only!
        [SerializeField] private List<BGFilterFunction> functions = new List<BGFilterFunction>();

        public bool HasFunction
        {
            get
            {
                if (functions.Count > 0) return true;
                foreach (var functionGroup in functionGroups)
                    if (functionGroup.HasFunction)
                        return true;
                return false;
            }
        }

        private string OperatorAsString => Or ? "OR" : "AND";

        public override string Name => "Group (" + OperatorAsString + ")";

        public override string Error
        {
            get
            {
                foreach (var functionGroup in functionGroups)
                {
                    var error = functionGroup.Error;
                    if (error != null) return error;
                }

                foreach (var function in functions)
                {
                    var error = function.Error;
                    if (error != null) return error;
                }

                return null;
            }
        }

        public BGFilterFunctionGroup()
        {
        }

        public BGFilterFunctionGroup(BGFilterFunctionGroup other)
        {
            CopyFrom(other);
        }

        public void Remove(BGFilterFunction function)
        {
            functions.Remove(function);
        }

        public void Add(BGFilterFunctionGroup functionGroup)
        {
            functionGroups.Add(functionGroup);
        }

        public void Add(BGFilterFunction function)
        {
            functions.Add(function);
        }

        public void Remove(BGFilterFunctionGroup functionGroup)
        {
            functionGroups.Remove(functionGroup);
        }

        public void ForEachFunction(Action<BGFilterFunction> action)
        {
            foreach (var function in functions) action(function);
        }

        public void ForEachFunctionGroup(Action<BGFilterFunctionGroup> action)
        {
            foreach (var functionGroup in functionGroups) action(functionGroup);
        }


        public virtual List<BGEntity> Filter(List<BGEntity> entities)
        {
            if (functionGroups.Count == 0 && functions.Count == 0) return entities;

            //========Or
            if (Or)
            {
                var result = new List<BGEntity>();
                foreach (var functionGroup in functionGroups)
                {
                    var filteredList = functionGroup.Filter(entities);
                    result = result.Union(filteredList).ToList();
                }

                foreach (var function in functions)
                {
                    var filteredList = function.Filter(entities);
                    result = result.Union(filteredList).ToList();
                }

                result = entities.Intersect(result).ToList();
                return result;
            }
            //========And
            else
            {
                var result = entities;
                foreach (var functionGroup in functionGroups)
                {
                    var filteredList = functionGroup.Filter(entities);
                    result = result.Intersect(filteredList).ToList();
                    if (result.Count == 0) return result;
                }

                foreach (var function in functions)
                {
                    var filteredList = function.Filter(entities);
                    result = result.Intersect(filteredList).ToList();
                    if (result.Count == 0) return result;
                }

                result = entities.Intersect(result).ToList();
                return result;
            }
        }

        public virtual void Clear()
        {
            functionGroups.Clear();
            functions.Clear();
        }

        public override string ToString()
        {
            if (functionGroups.Count == 0 && functions.Count == 0) return "";
            var result = "(";
            foreach (var functionGroup in functionGroups)
            {
                if (result.Length != 1) result += " " + OperatorAsString + " ";
                result += functionGroup.ToString();
            }

            foreach (var function in functions)
            {
                if (result.Length != 1) result += " " + OperatorAsString + " ";
                result += function.ToString();
            }

            result += ")";
            return result;
        }

        public void Setup()
        {
            foreach (var functionGroup in functionGroups)
            {
                functionGroup.Parent = this;
                functionGroup.Setup();
            }

            foreach (var function in functions) function.Parent = this;
        }

        protected void CopyFrom(BGFilterFunctionGroup source)
        {
            Clear();
            if (source != null)
            {
                or = source.or;
                foreach (var functionGroup in source.functionGroups) functionGroups.Add(new BGFilterFunctionGroup(functionGroup));
                foreach (var function in source.functions) functions.Add(new BGFilterFunction(function));
            }
        }
    }
}