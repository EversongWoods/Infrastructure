/*
<copyright file="BGRuntimeFieldManager.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Origine.BGDatabase
{
    public abstract class BGRuntimeFieldManager : ICloneable
    {
        private static readonly List<Tuple<Type, BGRuntimeFieldManager>> type2Manager = new List<Tuple<Type, BGRuntimeFieldManager>>();

        private static List<Tuple<Type, BGRuntimeFieldManager>> Type2Manager
        {
            get
            {
                if (type2Manager.Count != 0) return type2Manager;

                var managerTypes = BGUtil.GetAllSubTypes(typeof(BGRuntimeFieldManager));
                foreach (var managerType in managerTypes)
                {
                    var attribute = BGRuntimeUtility.GetAttribute<BGFieldManagerAttribute>(managerType);
                    if (attribute?.FieldType == null) continue;
                    type2Manager.Add(Tuple.Create(attribute.FieldType, (BGRuntimeFieldManager) Activator.CreateInstance(managerType)));
                }

                return type2Manager;
            }
        }

        public static BGRuntimeFieldManager GetManager(Type fieldType)
        {
            var tuple = Type2Manager.Find(t => t.Item1.IsAssignableFrom(fieldType));
            if (tuple == null) return new BGRuntimeFieldManagerDefault();
            try
            {
                return (BGRuntimeFieldManager) tuple.Item2.Clone();
            }
            catch (Exception e)
            {
                Debug.LogError($"Can not create a manager for {fieldType.FullName}. Using default manager");
                Debug.LogException(e);
                return new BGRuntimeFieldManagerDefault();
            }
        }

        public object Clone() => Activator.CreateInstance(GetType());

        public static void Reset() => type2Manager.Clear();

        public abstract void Edit(BGFieldCellContext context);

        protected static object GetValue(BGFieldCellContext context) => context.field.GetValue(context.entity.Index);

        public class BGRuntimeFieldManagerDefault : BGRuntimeFieldManager
        {
            public override void Edit(BGFieldCellContext context)
            {
                var val = GetValue(context); 
                context.styles[0] = context.DefaultCellStyle; 
                if (!BGRuntimeEntitiesTableCustomProcessor.PreProcess(context))
                {
                    GUILayout.Label(val == null ? "null" : val.ToString(), context.styles[0] , context.options);
                    BGRuntimeEntitiesTableCustomProcessor.PostProcess(context);
                }
            }
        }

        public partial class BGFieldManagerAttribute : Attribute
        {
            public Type FieldType { get; set; }
        }
    }
}