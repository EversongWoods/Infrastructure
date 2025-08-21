using System;
using UnityEngine;

namespace Origine.BGDatabase
{
    [Serializable]
    public class BGViewReference
    {
        [SerializeField] protected long viewIdKey1;
        [SerializeField] protected long viewIdKey2;

        //non serializable
        private BGMetaView view;

        /// <summary>
        /// view constraint is used to limit view selection to the single view 
        /// </summary>
        public virtual BGId ViewIdConstraint => BGId.Empty;


        /// <summary>
        /// Referenced table
        /// </summary>
        public BGMetaView View
        {
            get
            {
                if (view?.IsDeleted == false && view.Id.IsEqual(viewIdKey1, viewIdKey2)) return view;

                var idConstraint = ViewIdConstraint;
                view = BGRepo.I.GetView(idConstraint.IsEmpty ? new BGId(viewIdKey1, viewIdKey2) : idConstraint);
                return view;
            }
            set
            {
                if (value == null) Reset();
                else
                {
                    value.Id.ToLongKeys(out viewIdKey1, out viewIdKey2);
                    view = value;
                }
            }
        }

        /// <summary>
        /// Referenced table ID as string
        /// </summary>
        public BGId ViewId => new BGId(viewIdKey1, viewIdKey2);

        /// <summary>
        /// Clears references to database objects
        /// </summary>
        public virtual void ClearDatabaseReferences() => view = null;

        /// <summary>
        /// Reset internal state
        /// </summary>
        public virtual void Reset()
        {
            viewIdKey1 = viewIdKey2 = 0;
            view = null;
        }

        protected bool Equals(BGViewReference other) => viewIdKey1 == other.viewIdKey1 && viewIdKey2 == other.viewIdKey2;

        public override bool Equals(object obj)
        {
            if (obj is null) return false;
            if (ReferenceEquals(this, obj)) return true;
            return obj is BGViewReference otherRef && Equals(otherRef);
        }

        public override int GetHashCode() => HashCode.Combine(viewIdKey1, viewIdKey2);
    }
}