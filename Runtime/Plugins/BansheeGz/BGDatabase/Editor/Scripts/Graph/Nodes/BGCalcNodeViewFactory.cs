/*
<copyright file="BGCalcNodeViewFactory.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public static class BGCalcNodeViewFactory
    {
        private static Dictionary<Type, BGCalcNodeViewProvider> customNodes;

        private static Dictionary<Type, BGCalcNodeViewProvider> CustomNodes
        {
            get
            {
                if (customNodes != null) return customNodes;
                customNodes = new Dictionary<Type, BGCalcNodeViewProvider>();
                var implementations = BGUtil.GetAllImplementations(typeof(BGCalcNodeViewProvider));
                if (implementations != null && implementations.Count > 0)
                    foreach (var implementation in implementations)
                        try
                        {
                            var factory = Activator.CreateInstance(implementation) as BGCalcNodeViewProvider;
                            customNodes[factory.Type] = factory;
                        }
                        catch (Exception e)
                        {
                            Debug.LogException(e);
                        }

                return customNodes;
            }
        }

        public static BGCalcNodeView Create(BGCalcGraphView graph, BGCalcUnitI unit)
        {
            BGCalcNodeView result;
            switch (unit)
            {
                case BGCalcUnitGraphStart unitStart:
                {
                    result = new BGCalcNodeViewStart(graph, unitStart);
                    break;
                }
                case BGCalcUnitLiteral unitConstant:
                {
                    result = new BGCalcNodeViewLiteral(graph, unitConstant);
                    break;
                }
                case BGCalcUnitDbGet unitDbGet:
                {
                    result = new BGCalcNodeViewRowBased(graph, unitDbGet, 1);
                    break;
                }
                case BGCalcUnitDbSet unitDbSet:
                {
                    result = new BGCalcNodeViewRowBased(graph, unitDbSet, 2);
                    break;
                }
                case BGCalcUnitWithInPortsCount listCreate:
                {
                    result = new BGCalcNodeViewWithInPortsCount(graph, listCreate);
                    break;
                }
                case BGCalcUnitGetMeta getMeta:
                {
                    result = new BGCalcNodeViewSourceBased(graph, getMeta);
                    break;
                }
                case BGCalcUnitGetField getField:
                {
                    result = new BGCalcNodeViewSourceBased(graph, getField);
                    break;
                }
                case BGCalcUnitGetEntity getEntity:
                {
                    result = new BGCalcNodeViewSourceBased(graph, getEntity);
                    break;
                }
                case BGCalcUnitEnumLiteral enumLiteral:
                {
                    result = new BGCalcNodeViewEnumLiteral(graph, enumLiteral);
                    break;
                }
                case BGCalcUnitCallCalculated callCalculated:
                {
                    result = new BGCalcNodeViewCallCalculated(graph, callCalculated);
                    break;
                }
                default:
                {
                    result = CustomNodes.TryGetValue(unit.GetType(), out var provider) ? provider.Create(graph, unit) : new BGCalcNodeView(graph, unit);
                    break;
                }
            }

            return result;
        }

        public interface BGCalcNodeViewProvider
        {
            //target unit type  
            Type Type { get; }

            //create custom unit view
            BGCalcNodeView Create(BGCalcGraphView graph, BGCalcUnitI unit);
        }
    }
}