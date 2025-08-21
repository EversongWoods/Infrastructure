/*
<copyright file="BGFilterOperatorA.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public abstract partial class BGFilterOperatorA : BGConfigurableI
    {
        //=================================================================
        //                        Static
        //=================================================================
        private static List<BGFilterOperatorA> operators;

        private static List<BGFilterOperatorA> Operators
        {
            get
            {
                if (operators != null) return operators;
                operators = new List<BGFilterOperatorA>();
                var subTypes = BGUtil.GetAllSubTypes(typeof(BGFilterOperatorA));
                foreach (var subType in subTypes)
                {
                    BGFilterOperatorA op;
                    try
                    {
                        op = Create(subType);
                    }
                    catch (Exception e)
                    {
                        Debug.Log("BGDatabase WARNING! Can not create operator of type " + subType.FullName + ". Exception is printed below.");
                        Debug.LogException(e);
                        continue;
                    }

                    if (operators.Contains(op))
                    {
                        Debug.Log("BGDatabase WARNING! Can not add operator with name " + op.Name + ". Duplicate operator with such name.");
                        continue;
                    }

                    operators.Add(op);
                }

                return operators;
            }
        }

        public static List<BGFilterOperatorA> GetOperators(BGField field)
        {
            return Operators.FindAll(o => o.Support(field));
        }

        public static string GetEntityValue(BGField field, BGEntity entity)
        {
            var valueProviderI = field as BGCustomSearchValueProviderI;
            var entityValue = valueProviderI != null ? valueProviderI.GetSearchValue(entity.Index) : field.ToString(entity.Index);
            return entityValue;
        }

        public static BGFilterOperatorA Create(Type operatorType)
        {
            return BGUtil.Create<BGFilterOperatorA>(operatorType, true);
        }

        //=================================================================
        //                        Methods
        //=================================================================

        /// <summary>
        /// return unique name
        /// </summary>
        public abstract string Name { get; }

        /// <summary>
        /// return operator description
        /// </summary>
        public virtual string Description => null;

        /// <summary>
        /// return true if field is supported
        /// </summary>
        public abstract bool Support(BGField field);

        /// <summary>
        /// filter entities  
        /// </summary>
        public abstract List<BGEntity> Filter(List<BGEntity> entities, BGFilterFunction function);

        /// <summary>
        /// Override this function if operator has parameters
        /// </summary>
        /// <param name="filterFunction"></param>
        public virtual void Gui(BGFilterFunction filterFunction)
        {
        }

        /// <summary>
        /// Override this function to notify about errors
        /// </summary>
        public virtual string GetError(BGFilterFunction function)
        {
            return null;
        }

        public virtual string ConfigToString()
        {
            return null;
        }

        public virtual void ConfigFromString(string config)
        {
        }

        //=================================================================
        //                        Base methods overrides
        //=================================================================
        public override bool Equals(object obj)
        {
            var operatorA = obj as BGFilterOperatorA;
            return operatorA != null && string.Equals(Name, operatorA.Name);
        }

        public override int GetHashCode()
        {
            return Name.GetHashCode();
        }

        public virtual string ToString(BGFilterFunction function)
        {
            return Name;
        }
    }
}