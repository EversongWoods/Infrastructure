/*
<copyright file="BGMetaReference.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEngine;

namespace Origine.BGDatabase
{
    /// <summary>
    /// Reference to the database table
    /// </summary>
    [Serializable]
    public class BGMetaReference 
    {
        [SerializeField] protected string metaId;

        //non serializable
        private BGMetaEntity meta; 
        private BGId lastMetaId;
        private string lastMetaIdStr;
        
        /// <summary>
        /// meta constraint is used to limit table selection to the single table 
        /// </summary>
        public virtual BGId MetaIdConstraint => BGId.Empty;

        
        /// <summary>
        /// Referenced table
        /// </summary>
        public BGMetaEntity Meta
        {
            get
            {
                if (meta?.IsDeleted == false && meta.Id == lastMetaId && string.CompareOrdinal(lastMetaIdStr, metaId) == 0) return meta;
                
                var idConstraint = MetaIdConstraint;
                if (idConstraint.IsEmpty)
                {
                    lastMetaIdStr = metaId;
                    lastMetaId = BGId.Parse(metaId);
                    meta = BGRepo.I.GetMeta(lastMetaId);
                }
                else
                {
                    lastMetaIdStr = idConstraint.ToString();
                    lastMetaId = idConstraint;
                    meta = BGRepo.I.GetMeta(idConstraint);
                }
                return meta;
            }
            set => metaId = value?.Id.ToString();
        }

        /// <summary>
        /// Referenced table ID as string
        /// </summary>
        public string MetaId => metaId;

        /// <summary>
        /// Clears references to database objects
        /// </summary>
        public virtual void ClearDatabaseReferences() => meta = null;

        /// <summary>
        /// Reset internal state
        /// </summary>
        public virtual void Reset()
        {
            meta = null;
            metaId = null;
            lastMetaIdStr = null;
        }

        //==================================== Serialization


        //==================================== Equality
        protected bool Equals(BGMetaReference other) => metaId == other.metaId;

        public override bool Equals(object obj)
        {
            if (ReferenceEquals(null, obj)) return false;
            if (ReferenceEquals(this, obj)) return true;
            if (obj.GetType() != this.GetType()) return false;
            return Equals((BGMetaReference)obj);
        }

        public override int GetHashCode() => (metaId != null ? metaId.GetHashCode() : 0);

    }
}