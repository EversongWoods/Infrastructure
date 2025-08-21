/*
<copyright file="BGRuntimeEntitiesTableCustomProcessor.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/

using System;
using UnityEngine;

namespace Origine.BGDatabase
{
    public static class BGRuntimeEntitiesTableCustomProcessor
    {
        private static bool inited;
        private static BGRuntimeEntitiesTableCustomProcessorI Processor;

        public static void Init()
        {
            if (inited) return;
            inited = true;
            var types = BGUtil.GetAllImplementations(typeof(BGRuntimeEntitiesTableCustomProcessorI));
            if (types == null || types.Count <= 0) return;
            try
            {
                Processor = Activator.CreateInstance(types[0]) as BGRuntimeEntitiesTableCustomProcessorI;
            }
            catch (Exception e)
            {
                Debug.Log("Can not create BGRuntimeEntitiesTableCustomProcessorI using type " + types[0].FullName );
                Debug.LogException(e);
            }
        }

        public static bool PreProcess(BGCellContext context)
        {
            if (Processor == null) return false;
            return Processor.PreProcess(context);
        }
        public static void PostProcess(BGCellContext context)
        {
            if (Processor == null) return;
            Processor.PostProcess(context);
        }

        public static void Reset()
        {
            inited = false;
            Processor = null;
        }

        public static bool Edit(BGFieldCellContext context)
        {
            if (Processor == null) return false;
            return Processor.Edit(context);
        }
    }

    /// <summary>
    /// Custom processor, which can override how a cell is shown and behaves
    /// </summary>
    public interface BGRuntimeEntitiesTableCustomProcessorI
    {
        /// <summary>
        /// May override some cell properties. Called before manager is drawing the cell 
        /// </summary>
        bool PreProcess(BGCellContext context);
        /// <summary>
        /// May apply some post process effects. Called after manager is drawn the cell 
        /// </summary>
        void PostProcess(BGCellContext context);
        /// <summary>
        /// Completely override cell GUI. Return false if cell was not drawn and true if cell was drawn
        /// </summary>
        bool Edit(BGFieldCellContext context);
    }

    public class PreprocessContext
    {
        public GUIStyle style;
        public BGField field;
        public BGEntity entity;
    }
}