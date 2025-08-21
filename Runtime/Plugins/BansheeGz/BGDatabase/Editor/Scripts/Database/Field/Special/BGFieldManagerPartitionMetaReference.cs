/*
<copyright file="BGFieldManagerPartitionMetaReference.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;
using UnityEditor;

namespace Origine.BGDatabase.Editor
{
    public class BGFieldManagerPartitionMetaReference : BGFieldManagerMetaReference
    {
        public override void Open(BGField field, BGEntity entity)
        {
            base.Open(field, entity);

            var castedField = (BGFieldMetaReference)field;
            var existing = new HashSet<BGMetaEntity>(); 
            field.Meta.ForEachEntity(e =>
            {
                if (e.Index == entity.Index) return;
                
                var refMeta = castedField[e.Index];
                if (refMeta == null) return;
                existing.Add(refMeta);
            });
            
            list.customFilter = meta =>
            {
                if(!BGAddonPartition.IsSupportedForVerticalPartitioning(meta)) return false;
                if (existing.Contains(meta)) return false;
                return true;
            };
        }
    }
}